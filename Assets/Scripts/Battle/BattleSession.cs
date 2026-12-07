using System.Linq;
using UnityEngine;

public class BattleSession
{
    private readonly BattleMapBuilder mapBuilder = new();

    private MonsterSpawner spawner;
    private WaveRunner waveRunner;

    public void StartBattle(int levelId)
    {
        var tables = GameConfig.Tables;

        if (!tables.TbLevel.DataMap.TryGetValue(levelId, out var level))
            throw new System.InvalidOperationException($"找不到关卡配置 {levelId}");

        if (!tables.TbLevelWave.DataMap.TryGetValue(levelId, out var levelWave))
            throw new System.InvalidOperationException($"找不到关卡 {levelId} 的出怪配置");

        EndBattle();
        mapBuilder.CreateMap(levelId);

        spawner = new MonsterSpawner(level.LevelMapEditorData.RoadPath);
        waveRunner = new WaveRunner(spawner.Spawn);

        waveRunner.StartBattle(levelWave.WaveInfo);
    }

    public void Tick(float deltaTime)
    {
        if (deltaTime <= 0f)
            return;

        waveRunner?.Tick(deltaTime);
    }

    public void EndBattle()
    {
        waveRunner = null;

        spawner?.Clear();
        spawner = null;
    }
}
