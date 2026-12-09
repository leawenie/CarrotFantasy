using System.Linq;
using UnityEngine;

public enum SessionState
{
    Idle,
    Running,
    Defeated,
    Victory,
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

        mapBuilder.CreateMap(levelId);

        InitCarrot(level);

        spawner = new MonsterSpawner(level.LevelMapEditorData.RoadPath);
        waveRunner = new WaveRunner(spawner.Spawn);

        waveRunner.StartBattle(levelWave.WaveInfo);

        State = SessionState.Running;
        Time.timeScale = 1;
    }

    public bool TryDeductBuildFee(int turretId)
    {
        cfg.TurretConfig config = GameConfig.Tables.TbTurret.Get(turretId);
        int cost = config.UpgradeCost[0];
        if (PlayerGold < cost)
            return false;

        PlayerGold -= cost;
        return true;
    }

    public bool TryDeductUpgradeFee(int turretId, int currentLevel)
    {
        cfg.TurretConfig config = GameConfig.Tables.TbTurret.Get(turretId);
        bool reachMaxLevel = currentLevel >= config.UpgradeCost.Count;
        if (reachMaxLevel)
            return false;

        int cost = config.UpgradeCost[currentLevel];
        if (PlayerGold < cost)
            return false;

        PlayerGold -= cost;
        return true;
    }

    public bool TryReturnPremium(int turretId, int currentLevel)
    {
        cfg.TurretConfig config = GameConfig.Tables.TbTurret.Get(turretId);
        int levelIndex = currentLevel - 1;
        if (levelIndex < 0)
            return false;

        int premium = config.DemolishCost[levelIndex];
        PlayerGold += premium;
        return true;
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
        Debug.Log(PlayerGold);
        if (!carrot.IsAlive)
        {
            State = SessionState.Defeated;
            Time.timeScale = 0;
            BattleEvent_SettleResult result = new BattleEvent_SettleResult
            {
                LevelId = levelId,
                IsVictory = false,
                MaxWave = waveRunner?.MaxWave ?? 0,
                WipeWave = spawner?.GetPlayerWipeWaveIndex() ?? 0,
            };
            EventBus.Global.Publish(BattleEventNames.Settle, result);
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
            BattleEvent_SettleResult result = new BattleEvent_SettleResult
            {
                LevelId = levelId,
                IsVictory = true,
                MaxWave = waveRunner?.MaxWave ?? 0,
                WipeWave = spawner?.GetPlayerWipeWaveIndex() ?? 0,
            };
            EventBus.Global.Publish(BattleEventNames.Settle, result);
        }
    }

    public void EndBattle()
    {
        State = SessionState.Idle;
        waveRunner = null;

        spawner?.Clear();
        spawner = null;

        if (carrot != null)
        {
            carrot.Rest();
            Object.Destroy(carrot.gameObject);
        }
        carrot = null;
    }
}
