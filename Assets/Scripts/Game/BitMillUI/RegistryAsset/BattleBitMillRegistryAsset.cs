using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BitMillBattleRegistry", menuName = "BitMillUI/Registry/Battle")]
public sealed class BattleBitMillRegistryAsset : BitMillRegistryAsset
{
    public override IBitMillRegistry CreateRegistry(
        PanelManager panelManager,
        Func<IViewTick, IDisposable> registerTick
    )
    {
        return new BattleUI_GeneratedRegistry(panelManager, registerTick);
    }
}
