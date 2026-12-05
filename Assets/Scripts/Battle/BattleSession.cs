using UnityEngine;

public class BattleSession
{
    private BattleMapBuilder mapBuilder;

    public BattleSession()
    {
        mapBuilder = new BattleMapBuilder();
    }

    public void StartBattle(int levelId)
    {
        if (mapBuilder == null)
            return;

        mapBuilder.CreateMap(levelId);
    }
}
