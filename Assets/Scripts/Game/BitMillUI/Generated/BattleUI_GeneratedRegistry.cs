using System;
using System.Collections.Generic;

public sealed class BattleUI_GeneratedRegistry : IBitMillRegistry
{
    private readonly PanelManager panelManager;

    public BattleUI_GeneratedRegistry(PanelManager panelManager)
    {
        this.panelManager = panelManager ?? throw new ArgumentNullException(nameof(panelManager));
    }

    public BitMillModuleInstance Create(string moduleId)
    {
        switch (moduleId)
        {
            case "TestPanel":
                return CreateModule0();
            default:
                throw new ArgumentException($"BitMillUI 未注册模块 '{moduleId}'。", nameof(moduleId));
        }
    }

    private BitMillModuleInstance CreateModule0()
    {
        var unbindActions = new List<Action>(2);

        try
        {
            var viewModel = new TestPanelViewModel();
            viewModel.BindModels();

            var panelLifecycle = new ModulePanelLifecycle();
            var view0 = new testview();
            view0.SetPanelLifecycle(panelLifecycle);
            unbindActions.Add(view0.UnBind);
            unbindActions.Add(panelLifecycle.UnregisterPanels);

            view0.Bind(viewModel, panelManager);

            return new BitMillModuleInstance(unbindActions.ToArray());
        }
        catch
        {
            new BitMillModuleInstance(unbindActions.ToArray()).Unbind();
            throw;
        }
    }
}
