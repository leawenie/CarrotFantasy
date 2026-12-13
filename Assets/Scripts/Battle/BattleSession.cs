using System;
using System.Collections.Generic;
using UnityEngine;

public enum SessionState
{
    Idle,
    Running,
    Defeated,
    Victory,
}

public struct UnitKilledEventParam
{
    public KilledUnitType UnitType;
    public int Id;
}

public enum KilledUnitType
{
    Monster,
    Obstacle,
}

public class BattleSession
{
    private readonly BattleMapBuilder mapBuilder = new();

    private MonsterSpawner spawner;
    private WaveRunner waveRunner;
    public SessionState State { get; private set; } = SessionState.Idle;
    public int PlayerGold { get; private set; }

    private Carrot carrot;
    private int levelId;
    private BattleLootRoller roller;

    private IDisposable unitKilledEvent;
    private Dictionary<int, int> levelLoots = new();

    public void StartBattle(int levelId)
    {
        var tables = GameConfig.Tables;

        if (!tables.TbLevel.DataMap.TryGetValue(levelId, out var level))
            throw new System.InvalidOperationException($"找不到关卡配置 {levelId}");

        if (!tables.TbLevelWave.DataMap.TryGetValue(levelId, out var levelWave))
            throw new System.InvalidOperationException($"找不到关卡 {levelId} 的出怪配置");

        EndBattle();
        this.levelId = levelId;
        this.PlayerGold = level.InitialGold;
        this.roller = new BattleLootRoller();

        GridManager.Instance.SetCurrentLevel(levelId);
        mapBuilder.CreateMap(levelId);

        InitCarrot(level);

        spawner = new MonsterSpawner(level.LevelMapEditorData.RoadPath);
        waveRunner = new WaveRunner(spawner.Spawn);

        waveRunner.StartBattle(levelWave.WaveInfo);

        HandleEvents();

        State = SessionState.Running;
        Time.timeScale = 1;
    }

    private void HandleEvents()
    {
        unitKilledEvent?.Dispose();
        unitKilledEvent = EventBus.Global.Subscribe(
            BattleEventNames.UnitKilled,
            (UnitKilledEventParam param) => OnUnitKilled(param)
        );
    }

    public void OnUnitKilled(UnitKilledEventParam param)
    {
        if (State != SessionState.Running)
            return;

        LootDrop result = new LootDrop { Id = -1, Count = -1 };
        switch (param.UnitType)
        {
            case KilledUnitType.Monster:
                result = roller.RollMonster(param.Id);
                break;
            case KilledUnitType.Obstacle:
                result = roller.RollObstacle(param.Id);
                break;
            default:
                break;
        }
        GiveReward(result.Id, result.Count);
    }

    private void PublishSettlement(bool isVictory)
    {
        var result = new BattleEvent_SettleResult
        {
            LevelId = levelId,
            IsVictory = isVictory,
            MaxWave = waveRunner?.MaxWave ?? 0,
            WipeWave = spawner?.GetPlayerWipeWaveIndex() ?? 0,
            Loots = new Dictionary<int, int>(levelLoots),
        };

        EventBus.Global.Publish(BattleEventNames.Settle, result);
    }

    private void GiveReward(int rewardId, int count)
    {
        switch (rewardId)
        {
            case 1001:
                AddGold(count);
                break;
            case 1002:
                bool suc = levelLoots.TryAdd(rewardId, count);
                if (!suc)
                    levelLoots[rewardId] += count;
                break;
            default:
                break;
        }
    }

    public bool CanAfford(int cost)
    {
        return cost >= 0 && PlayerGold >= cost;
    }

    public void SpendGold(int cost)
    {
        if (!CanAfford(cost))
            throw new System.InvalidOperationException($"无法扣除 {cost} 金币");

        PlayerGold -= cost;
    }

    public void AddGold(int amount)
    {
        if (amount < 0)
            throw new System.ArgumentOutOfRangeException(nameof(amount));

        PlayerGold += amount;
    }

    private void InitCarrot(cfg.LevelConfig level)
    {
        GameObject carrot = GameObject.Instantiate(
            AssetProvider.Instance.CarrotPrefab,
            AssetProvider.Instance.PathRoot,
            false
        );
        int pathEndIndex = level.LevelMapEditorData.RoadPath[
            level.LevelMapEditorData.RoadPath.Count - 1
        ];
        GridItem endPathGrid = GridManager.Instance.GetGridByIndex(pathEndIndex);
        carrot.transform.position = endPathGrid.gameObject.transform.position;
        this.carrot = carrot.GetComponent<Carrot>();
        carrot.GetComponent<Carrot>().Init(10);
        carrot.SetActive(true);
    }

    public void Tick(float deltaTime)
    {
        if (State != SessionState.Running)
            return;
        if (!carrot.IsAlive)
        {
            State = SessionState.Defeated;
            Time.timeScale = 0;
            PublishSettlement(false);
            return;
        }

        if (deltaTime <= 0f)
            return;

        waveRunner?.Tick(deltaTime);
        spawner?.Tick();

        if (waveRunner.IsFinished && spawner.GetAliveMonsterCount() == 0)
        {
            State = SessionState.Victory;
            Time.timeScale = 0;
            PublishSettlement(true);
            Debug.Log(levelId);
            GameManager.Instance.ProgressService.ApplyBattleResult(levelId, true, levelLoots);
        }
    }

    public void EndBattle()
    {
        mapBuilder.EndBattle();
        GridManager.Instance.SetCurrentLevel(-1);
        levelLoots.Clear();
        State = SessionState.Idle;
        waveRunner = null;

        roller = null;
        unitKilledEvent?.Dispose();
        unitKilledEvent = null;

        spawner?.Clear();
        spawner = null;

        if (carrot != null)
        {
            carrot.Rest();
            UnityEngine.Object.Destroy(carrot.gameObject);
        }
        carrot = null;
    }
}
