using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum GenerateWaveResult
{
    Successed,
    Uninitialized,
    ReachMaxWave,
    NotFoundPrefab,
    NotYetTime,
}

public class WaveRunner
{
    private readonly Action<int> spawnMonster;

    private (float Time, int MonsterId)[] schedule = Array.Empty<(float Time, int MonsterId)>();

    private int nextSpawnIndex;
    private float elapsed;

    public bool IsFinished => nextSpawnIndex >= schedule.Length;

    public WaveRunner(Action<int> spawnMonster)
    {
        this.spawnMonster = spawnMonster;
    }

    public void StartBattle(System.Collections.Generic.IEnumerable<cfg.WaveConfig> groups)
    {
        var entries = new List<(float Time, int MonsterId)>();

        foreach (var group in groups)
        {
            for (int i = 0; i < group.Count; i++)
            {
                float spawnTime = group.StartTime + i * group.Interval;
                entries.Add((spawnTime, group.MonsterId));
            }
        }
        schedule = entries.OrderBy(entry => entry.Time).ToArray();
        nextSpawnIndex = 0;
        elapsed = 0f;

        SpawnDueMonsters();
    }

    public void Tick(float deltaTime)
    {
        elapsed += deltaTime;
        SpawnDueMonsters();
    }

    private void SpawnDueMonsters()
    {
        while (!IsFinished && schedule[nextSpawnIndex].Time <= elapsed)
        {
            var entry = schedule[nextSpawnIndex];
            spawnMonster(entry.MonsterId);
            nextSpawnIndex++;
        }
    }
}
