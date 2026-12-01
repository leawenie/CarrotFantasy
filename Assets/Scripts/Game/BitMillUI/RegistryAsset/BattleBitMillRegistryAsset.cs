using UnityEngine;

[CreateAssetMenu(fileName = "BitMillBattleRegistry", menuName = "BitMillUI/Registry/Battle")]
public sealed class BattleBitMillRegistryAsset : BitMillRegistryAsset
{
    public override IBitMillRegistry CreateRegistry(PanelManager panelManager)
    {
        return new BattleUI_GeneratedRegistry(panelManager);
    }
}
