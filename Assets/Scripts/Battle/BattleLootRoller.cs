using UnityEngine;

public struct LootDrop
{
    public int Id;
    public int Count;
}

public class BattleLootRoller
{
    public LootDrop RollMonster(int monsterId)
    {
        float totalWeight = 0f;
        LootDrop fallbackDrop = new LootDrop { Id = -1, Count = -1 };

        if (
            !GameConfig.Tables.TbMonsterRewardPool.DataMap.TryGetValue(
                monsterId,
                out cfg.MonsterRewardPoolConfig pool
            )
        )
            return new LootDrop { Id = -1, Count = -1 };

        foreach (var item in pool.RewardPool)
        {
            if (item.Weight <= 0f)
                continue;

            totalWeight += item.Weight;
            fallbackDrop = new LootDrop { Id = item.RewardId, Count = item.Count };
        }

        if (totalWeight <= 0f)
            return new LootDrop { Id = -1, Count = -1 };

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        float cumulativeWeight = 0f;

        foreach (var item in pool.RewardPool)
        {
            if (item.Weight <= 0f)
                continue;

            cumulativeWeight += item.Weight;
            if (roll < cumulativeWeight)
                return new LootDrop { Id = item.RewardId, Count = item.Count };
        }

        return fallbackDrop;
    }

    public LootDrop RollObstacle(int obstacleId)
    {
        float totalWeight = 0f;
        LootDrop fallback = new LootDrop { Id = -1, Count = -1 };

        if (
            !GameConfig.Tables.TbObstacleRewardPool.DataMap.TryGetValue(
                obstacleId,
                out cfg.ObstacleRewardPoolConfig pool
            )
        )
            return new LootDrop { Id = -1, Count = -1 };

        foreach (var item in pool.RewardPool)
        {
            if (item.Weight <= 0f)
                continue;

            totalWeight += item.Weight;
            fallback = new LootDrop { Id = item.RewardId, Count = item.Count };
        }

        if (totalWeight <= 0f)
            return new LootDrop { Id = -1, Count = -1 };

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        float cumulativeWeight = 0f;

        foreach (var item in pool.RewardPool)
        {
            if (item.Weight <= 0f)
                continue;

            cumulativeWeight += item.Weight;
            if (roll < cumulativeWeight)
                return new LootDrop { Id = item.RewardId, Count = item.Count };
        }

        return fallback;
    }
}
