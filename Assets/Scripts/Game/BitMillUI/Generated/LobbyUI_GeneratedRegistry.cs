using System;
using System.Collections.Generic;

public sealed class LobbyUI_GeneratedRegistry : IBitMillRegistry
{
    private readonly PanelManager panelManager;
    private readonly Func<IViewTick, IDisposable> registerTick;

    public LobbyUI_GeneratedRegistry(PanelManager panelManager, Func<IViewTick, IDisposable> registerTick = null)
    {
        this.panelManager = panelManager ?? throw new ArgumentNullException(nameof(panelManager));
        this.registerTick = registerTick;
    }

    private void RegisterViewTick(object view, List<Action> unbindActions)
    {
        if (registerTick != null && view is IViewTick tickable)
            unbindActions.Add(registerTick(tickable).Dispose);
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
        var unbindActions = new List<Action>(3);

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
            RegisterViewTick(view0, unbindActions);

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
        var unbindActions = new List<Action>(7);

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
            RegisterViewTick(view0, unbindActions);
            view1.Bind(viewModel, panelManager);
            RegisterViewTick(view1, unbindActions);
            view2.Bind(viewModel, panelManager);
            RegisterViewTick(view2, unbindActions);

            return new BitMillModuleInstance(unbindActions.ToArray());
        }
        catch
        {
            new BitMillModuleInstance(unbindActions.ToArray()).Unbind();
            throw;
        }
    }
}
