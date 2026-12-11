using System.Collections.Generic;
using UnityEngine;

public sealed class PlayerProgressService
{
    private readonly PlayerSaveStore store;
    private readonly PlayerSaveData data;

    public PlayerProgressService(PlayerSaveStore store)
    {
        this.store = store;
        data = store.Load();
    }

    public void ApplyBattleResult(
        int levelId,
        bool isVictory,
        IReadOnlyDictionary<int, int> rewards
    )
    {
        if (isVictory)
        {
            var level = data.Levels.Find(item => item.LevelId == levelId);
            if (level == null)
            {
                level = new LevelProgressData { LevelId = levelId };
                data.Levels.Add(level);
            }

            level.Cleared = true;
        }

        foreach (var reward in rewards)
        {
            if (reward.Key <= 0 || reward.Value <= 0)
                continue;

            var item = data.InventoryItems.Find(entry => entry.ItemId == reward.Key);
            if (item == null)
            {
                item = new InventoryItemData { ItemId = reward.Key };
                data.InventoryItems.Add(item);
            }

            item.Count += reward.Value;
        }

        store.Save(data);
    }
}
