using System;
using System.Collections.Generic;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField]
    private string[] startupModuleIds = Array.Empty<string>();

    private readonly List<ModuleInstance> instances = new();

    //Services
    private PanelManager panelManger;

    private void Start()
    {
        panelManger = new PanelManager();
        GeneratedRegistry registry = new GeneratedRegistry(panelManger);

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
}
