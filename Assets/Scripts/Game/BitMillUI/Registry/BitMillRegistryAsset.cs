using UnityEngine;

public abstract class BitMillRegistryAsset : ScriptableObject
{
    public abstract IBitMillRegistry CreateRegistry(PanelManager panelManager);
}
