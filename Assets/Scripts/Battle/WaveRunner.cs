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
    private readonly Action<int, int> spawnMonster;

    private (float Time, int MonsterId)[] schedule = Array.Empty<(float Time, int MonsterId)>();

    private int nextSpawnIndex;
    private float elapsed;

    private System.Collections.Generic.Dictionary<int, int> waveSchedule = new();

    public bool IsFinished => nextSpawnIndex >= schedule.Length;
    public int MaxWave { get; private set; }

    public WaveRunner(Action<int, int> spawnMonster)
    {
        this.spawnMonster = spawnMonster;
    }

    public void StartBattle(System.Collections.Generic.IEnumerable<cfg.WaveConfig> groups)
    {
        var entries = new List<(float Time, int MonsterId)>();
        MaxWave = 0;
        foreach (var group in groups)
        {
            for (int i = 0; i < group.Count; i++)
            {
                float spawnTime = group.StartTime + i * group.Interval;
                entries.Add((spawnTime, group.MonsterId));
            }
            waveSchedule[entries.Count - 1] = group.WaveIndex;
            if (group.WaveIndex > MaxWave)
                MaxWave = group.WaveIndex;
        }
        schedule = entries.OrderBy(entry => entry.Time).ToArray();
        nextSpawnIndex = 0;
        elapsed = 0f;

        SpawnDueMonsters();
    }

    public void Rest()
    {
        MaxWave = 0;
        schedule = Array.Empty<(float Time, int MonsterId)>();
        nextSpawnIndex = 0;
        elapsed = 0f;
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
            int waveIndex = 0;
            foreach (var kvp in waveSchedule)
            {
                if (nextSpawnIndex <= kvp.Key)
                {
                    waveIndex = kvp.Value;
                    break;
                }
            }

            var entry = schedule[nextSpawnIndex];
            spawnMonster(entry.MonsterId, waveIndex);
            nextSpawnIndex++;
        }
    }
}
