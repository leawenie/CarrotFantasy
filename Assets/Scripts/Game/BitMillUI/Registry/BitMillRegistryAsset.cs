using System;
using UnityEngine;

public abstract class BitMillRegistryAsset : ScriptableObject
{
    public abstract IBitMillRegistry CreateRegistry(
        PanelManager panelManager,
        Func<IViewTick, IDisposable> registerTick
    );
}
