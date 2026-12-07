using System;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner
{
    private readonly List<int> roadPath;
    private readonly List<GameObject> spawnedMonsters = new();

    public MonsterSpawner(List<int> roadPath)
    {
        if (roadPath == null || roadPath.Count == 0)
            throw new InvalidOperationException("本关未配置怪物路径");

        this.roadPath = roadPath;
    }

    public void Spawn(int monsterId)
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
        instance.GetComponent<Monster>().Init(monsterId, roadPath);

        instance.SetActive(true);
    }

    public void Clear()
    {
        foreach (var monster in spawnedMonsters)
        {
            if (monster == null)
                continue;

            monster.SetActive(false);
            AssetProvider.Instance.Pool.Release(monster);
        }

        spawnedMonsters.Clear();
    }
}
