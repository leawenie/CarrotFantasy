using System;
using System.Collections.Generic;

public sealed class LobbyUI_GeneratedRegistry : IBitMillRegistry
{
    private readonly PanelManager panelManager;

    public LobbyUI_GeneratedRegistry(PanelManager panelManager)
    {
        this.panelManager = panelManager ?? throw new ArgumentNullException(nameof(panelManager));
    }

    public BitMillModuleInstance Create(string moduleId)
    {
        switch (moduleId)
        {
            case "MainPanel":
                return CreateModule0();
            case "NormalModePanel":
                return CreateModule1();
            default:
                throw new ArgumentException($"BitMillUI 未注册模块 '{moduleId}'。", nameof(moduleId));
        }
    }

    private BitMillModuleInstance CreateModule0()
    {
        var unbindActions = new List<Action>(2);

        try
        {
            var viewModel = new MainPanelViewModel();
            viewModel.BindModels();

            var panelLifecycle = new ModulePanelLifecycle();
            var view0 = new MainPanel();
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

    private BitMillModuleInstance CreateModule1()
    {
        var unbindActions = new List<Action>(4);

        try
        {
            var model0 = new LevelContentData();
            var model1 = new NormalModeContent();
            var viewModel = new NormalModePanelViewModel();
            viewModel.BindModels(model0, model1);

            var panelLifecycle = new ModulePanelLifecycle();
            var view0 = new LevelContent();
            view0.SetPanelLifecycle(panelLifecycle);
            unbindActions.Add(view0.UnBind);
            var view1 = new MapContent();
            view1.SetPanelLifecycle(panelLifecycle);
            unbindActions.Add(view1.UnBind);
            var view2 = new NormalModePanel();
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
