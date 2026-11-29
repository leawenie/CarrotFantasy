using System;
using System.Collections.Generic;

public sealed class GeneratedRegistry
{
    private readonly PanelManager panelManager;

    public GeneratedRegistry(PanelManager panelManager)
    {
        this.panelManager = panelManager ?? throw new ArgumentNullException(nameof(panelManager));
    }

    public ModuleInstance Create(string moduleId)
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

    private ModuleInstance CreateModule0()
    {
        var unbindActions = new List<Action>(1);

        try
        {
            var viewModel = new MainPanelViewModel();
            viewModel.BindModels();

            var view0 = new MainPanel();
            unbindActions.Add(view0.UnBind);
            view0.Bind(viewModel, panelManager);

            return new ModuleInstance(unbindActions.ToArray());
        }
        catch
        {
            new ModuleInstance(unbindActions.ToArray()).Unbind();
            throw;
        }
    }

    private ModuleInstance CreateModule1()
    {
        var unbindActions = new List<Action>(3);

        try
        {
            var viewModel = new NormalModePanelViewModel();
            viewModel.BindModels();

            var view0 = new LevelContent();
            unbindActions.Add(view0.UnBind);
            view0.Bind(viewModel, panelManager);

            var view1 = new MapContent();
            unbindActions.Add(view1.UnBind);
            view1.Bind(viewModel, panelManager);

            var view2 = new NormalModePanel();
            unbindActions.Add(view2.UnBind);
            view2.Bind(viewModel, panelManager);

            return new ModuleInstance(unbindActions.ToArray());
        }
        catch
        {
            new ModuleInstance(unbindActions.ToArray()).Unbind();
            throw;
        }
    }
}
