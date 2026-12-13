using System;
using System.Collections.Generic;
using UnityEngine;

public class BitMillBootstrap : MonoBehaviour
{
    [SerializeField]
    private string[] startupModuleIds = Array.Empty<string>();

    private readonly List<BitMillModuleInstance> instances = new();
    private readonly List<IViewTick> tickViews = new();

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
        bootstraped = false;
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
        tickViews.Clear();
    }

    public void BootstrapBitMillUI()
    {
        if (bootstraped)
            return;
        if (registryAsset == null)
            throw new InvalidOperationException("BitMillBootstrap 未配置 Registry。");

        panelManger = new PanelManager();

        var moduleIds = new HashSet<string>(StringComparer.Ordinal);

        try
        {
            IBitMillRegistry registry = registryAsset.CreateRegistry(panelManger, RegisterTick);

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
            bootstraped = true;
        }
        catch
        {
            UnbindModules();
            panelManger.UnregisterAllPanel();
            throw;
        }
    }

    private IDisposable RegisterTick(IViewTick view)
    {
        tickViews.Add(view);
        return new TickRegistration(() => tickViews.Remove(view));
    }

    private sealed class TickRegistration : IDisposable
    {
        private Action unregister;

        public TickRegistration(Action unregister)
        {
            this.unregister = unregister;
        }

        public void Dispose()
        {
            Action action = unregister;
            unregister = null;
            action?.Invoke();
        }
    }

    private void Update()
    {
        if (!bootstraped)
            return;

        float deltaTime = Time.deltaTime;
        foreach (IViewTick view in tickViews)
            view.Tick(deltaTime);
    }
}
