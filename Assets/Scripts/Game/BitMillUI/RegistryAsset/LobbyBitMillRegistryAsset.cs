using UnityEngine;

[CreateAssetMenu(fileName = "BitMillLobbyRegistry", menuName = "BitMillUI/Registry/Lobby")]
public sealed class LobbyRegistryAsset : BitMillRegistryAsset
{
    public override IBitMillRegistry CreateRegistry(PanelManager panelManager)
    {
        return new LobbyUI_GeneratedRegistry(panelManager);
    }
}
