using System;
using System.Collections.Generic;
using UnityEngine;

public class BitMillBootstrap : MonoBehaviour
{
    [SerializeField]
    private string[] startupModuleIds = Array.Empty<string>();

    private readonly List<BitMillModuleInstance> instances = new();

    //Services
    private PanelManager panelManger;

    [SerializeField]
    private BitMillRegistryAsset registryAsset;

    public bool ManualStart;
    private bool bootstraped;

    private void Start()
    {
        if (ManualStart)
            return;
        BootstrapBitMillUI();
    }

    private void OnDestroy()
    {
        UnbindModules();
        panelManger?.UnregisterAllPanel();
    }

    private void UnbindModules()
    {
        for (int index = instances.Count - 1; index >= 0; index--)
        {
            try
            {
                instances[index].Unbind();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
        }

        instances.Clear();
    }

    public void BootstrapBitMillUI()
    {
        if (bootstraped)
            return;
        if (registryAsset == null)
            throw new InvalidOperationException("BitMillBootstrap 未配置 Registry。");

        panelManger = new PanelManager();
        IBitMillRegistry registry = registryAsset.CreateRegistry(panelManger);

        var moduleIds = new HashSet<string>(StringComparer.Ordinal);

        try
        {
            foreach (string moduleId in startupModuleIds)
            {
                if (string.IsNullOrWhiteSpace(moduleId))
                    throw new InvalidOperationException("BitMillUI 的启动模块 ID 不能为空。");

                if (!moduleIds.Add(moduleId))
                    throw new InvalidOperationException(
                        $"BitMillUI 模块 '{moduleId}' 在同一个 Bootstrap 中重复配置。"
                    );

                instances.Add(registry.Create(moduleId));
            }
        }
        catch
        {
            UnbindModules();
            throw;
        }
        bootstraped = true;
    }
}
