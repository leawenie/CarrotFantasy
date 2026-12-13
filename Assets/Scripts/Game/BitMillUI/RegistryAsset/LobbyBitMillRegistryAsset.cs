using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BitMillLobbyRegistry", menuName = "BitMillUI/Registry/Lobby")]
public sealed class LobbyRegistryAsset : BitMillRegistryAsset
{
    public override IBitMillRegistry CreateRegistry(
        PanelManager panelManager,
        Func<IViewTick, IDisposable> registerTick
    )
    {
        return new LobbyUI_GeneratedRegistry(panelManager, registerTick);
    }
}
