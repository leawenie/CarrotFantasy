using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MonsterSpawner
{
    private readonly List<int> roadPath;
    private readonly List<GameObject> spawnedMonsters = new();
    private readonly Dictionary<int, List<GameObject>> monsterWaveMap = new();

    public MonsterSpawner(List<int> roadPath)
    {
        if (roadPath == null || roadPath.Count == 0)
            throw new InvalidOperationException("本关未配置怪物路径");

        this.roadPath = roadPath;
    }

    public void Spawn(int monsterId, int waveIndex)
    {
        var assets = AssetProvider.Instance;

        if (!assets.MonsterPrefabMap.TryGetValue(monsterId, out var prefab) || prefab == null)
        {
            throw new InvalidOperationException($"找不到怪物预制体 {monsterId}");
        }

        var startGrid = GridManager.Instance.GetGridByIndex(roadPath[0]);

        if (startGrid == null)
            throw new InvalidOperationException($"找不到出生格子 {roadPath[0]}");

        GameObject instance = assets.Pool.Get(prefab);
        instance.transform.SetParent(assets.MonsterRoot);
        instance.transform.position = startGrid.transform.position;

        spawnedMonsters.Add(instance);
        if (!monsterWaveMap.TryGetValue(waveIndex, out List<GameObject> list))
        {
            list = new List<GameObject>();
            monsterWaveMap[waveIndex] = list;
        }
        list.Add(instance);

        instance.GetComponent<Monster>().Init(monsterId, roadPath, OnMonsterDead);
        instance.SetActive(true);
    }

    public void Clear()
    {
        foreach (var monster in spawnedMonsters)
        {
            if (monster == null)
                continue;

            Monster monsterScript = monster.GetComponent<Monster>();
            monsterScript.Rest();
            monster.SetActive(false);
            AssetProvider.Instance.Pool.Release(monster);
        }

        spawnedMonsters.Clear();

        foreach (var kvp in monsterWaveMap)
        {
            for (int i = kvp.Value.Count - 1; i >= 0; i--)
            {
                kvp.Value.Clear();
            }
        }
        monsterWaveMap.Clear();
    }

    public void OnMonsterDead(GameObject monster)
    {
        if (!spawnedMonsters.Contains(monster))
            return;

        spawnedMonsters.Remove(monster);

        foreach (var kvp in monsterWaveMap)
        {
            kvp.Value.Remove(monster);
        }

        Monster monsterScript = monster.GetComponent<Monster>();
        monsterScript.Rest();
        AssetProvider.Instance.Pool.Release(monster);
    }

    private void CheckSpawnedMonsters()
    {
        for (int i = spawnedMonsters.Count - 1; i >= 0; i--)
        {
            GameObject monsterIns = spawnedMonsters[i];
            if (monsterIns == null)
            {
                spawnedMonsters.Remove(monsterIns);
                continue;
            }
            Monster monster = monsterIns.GetComponent<Monster>();
            if (!monster.IsAlive)
            {
                spawnedMonsters.Remove(monsterIns);
            }
        }

        foreach (var kvp in monsterWaveMap)
        {
            for (int i = kvp.Value.Count - 1; i >= 0; i--)
            {
                GameObject monsterIns = kvp.Value[i];
                if (monsterIns == null)
                {
                    kvp.Value.Remove(monsterIns);
                    continue;
                }
                Monster monster = monsterIns.GetComponent<Monster>();
                if (!monster.IsAlive)
                {
                    kvp.Value.Remove(monsterIns);
                }
            }
        }
    }

    public int GetPlayerWipeWaveIndex()
    {
        int wipeWave = 0;
        foreach (var kvp in monsterWaveMap.OrderBy(kvp => kvp.Key))
        {
            if (kvp.Value.Count == 0)
                wipeWave = kvp.Key;
        }
        return wipeWave;
    }

    public int GetAliveMonsterCount()
    {
        return spawnedMonsters.Count;
    }

    public void Tick()
    {
        // CheckSpawnedMonsters();
    }
}
