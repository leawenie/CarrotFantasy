using UnityEngine;

public abstract partial class View<TViewModel>
    where TViewModel : ViewModel
{
    protected TViewModel ViewModel { get; private set; }

    private PanelManager panelManager;

    public void Bind(TViewModel viewModel, PanelManager panelManager)
    {
        ViewModel = viewModel ?? throw new System.ArgumentNullException(nameof(viewModel));

        this.panelManager = panelManager
            ?? throw new System.ArgumentNullException(nameof(panelManager));

        OnBound();
    }

    public void UnBind()
    {
        if (ViewModel == null)
            return;
        try
        {
            OnUnbound();
        }
        finally
        {
            DisconnectAll();
            ViewModel = null;
        }
    }

    protected virtual void OnBound() { }

    protected virtual void OnUnbound() { }
}
