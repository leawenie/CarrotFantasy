using System;
using System.IO;
using UnityEngine;

[Serializable]
public sealed class PlayerSaveData
{
    public int Version;
    public System.Collections.Generic.List<LevelProgressData> Levels = new();
    public System.Collections.Generic.List<InventoryItemData> MonsterNestItems = new();
    public System.Collections.Generic.List<InventoryItemData> InventoryItems = new();
}

[Serializable]
public sealed class LevelProgressData
{
    public int LevelId;
    public bool Cleared;
}

[Serializable]
public sealed class InventoryItemData
{
    public int ItemId;
    public int Count;
}

public sealed class PlayerSaveStore
{
    public string SavePath { get; } =
        Path.Combine(Application.persistentDataPath, "player-save.json");

    public void Save(PlayerSaveData data)
    {
        string json = JsonUtility.ToJson(data, prettyPrint: true);
        string tempPath = SavePath + ".tmp";

        File.WriteAllText(tempPath, json);

        if (File.Exists(SavePath))
            File.Replace(tempPath, SavePath, null);
        else
            File.Move(tempPath, SavePath);
    }

    public PlayerSaveData Load()
    {
        if (!File.Exists(SavePath))
            return new PlayerSaveData();

        string json = File.ReadAllText(SavePath);

        return JsonUtility.FromJson<PlayerSaveData>(json)
            ?? throw new InvalidDataException($"存档内容无效：{SavePath}");
    }
}
