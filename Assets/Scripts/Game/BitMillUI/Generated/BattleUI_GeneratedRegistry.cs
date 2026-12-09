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
            case "BattleInteraction":
                return CreateModule0();
            case "Settle":
                return CreateModule1();
            default:
                throw new ArgumentException($"BitMillUI 未注册模块 '{moduleId}'。", nameof(moduleId));
        }
    }

    private BitMillModuleInstance CreateModule0()
    {
        var unbindActions = new List<Action>(3);

        try
        {
            var model0 = new BattleInteractionData();
            var viewModel = new BattleInteractionViewModel();
            viewModel.BindModels(model0);

            var panelLifecycle = new ModulePanelLifecycle();
            var view0 = new GridBuildPanel();
            view0.SetPanelLifecycle(panelLifecycle);
            unbindActions.Add(view0.UnBind);
            var view1 = new TurretUpgradePanel();
            view1.SetPanelLifecycle(panelLifecycle);
            unbindActions.Add(view1.UnBind);
            unbindActions.Add(panelLifecycle.UnregisterPanels);

            view0.Bind(viewModel, panelManager);
            view1.Bind(viewModel, panelManager);

            return new BitMillModuleInstance(unbindActions.ToArray());
        }
        catch
        {
            new BitMillModuleInstance(unbindActions.ToArray()).Unbind();
            throw;
        }
    }

    private BitMillModuleInstance CreateModule1()
    {
        var unbindActions = new List<Action>(4);

        try
        {
            var model0 = new SettleContentData();
            var viewModel = new SettleViewModel();
            viewModel.BindModels(model0);

            var panelLifecycle = new ModulePanelLifecycle();
            var view0 = new Defeat();
            view0.SetPanelLifecycle(panelLifecycle);
            unbindActions.Add(view0.UnBind);
            var view1 = new SettlePanel();
            view1.SetPanelLifecycle(panelLifecycle);
            unbindActions.Add(view1.UnBind);
            var view2 = new Win();
            view2.SetPanelLifecycle(panelLifecycle);
            unbindActions.Add(view2.UnBind);
            unbindActions.Add(panelLifecycle.UnregisterPanels);

            view0.Bind(viewModel, panelManager);
            view1.Bind(viewModel, panelManager);
            view2.Bind(viewModel, panelManager);

            return new BitMillModuleInstance(unbindActions.ToArray());
        }
        catch
        {
            new BitMillModuleInstance(unbindActions.ToArray()).Unbind();
            throw;
        }
    }
}
