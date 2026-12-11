using UnityEngine;

/// <summary>
/// View.Panels
/// </summary>
/// <typeparam name="TViewModel"></typeparam>
public abstract partial class View<TViewModel>
    where TViewModel : ViewModel
{
    protected void OpenPanel(string panelName) => panelManager.OpenPanel(panelName);

    protected void ClosePanel() => panelManager.ClosePanel();

    protected void BackPanel() => panelManager.BackPanel();

    public void NotifyOpened() => OnOpen();

    public void NotifyClosed() => OnClose();

    protected virtual void OnOpen() { }

    protected virtual void OnClose() { }

    private ModulePanelLifecycle panelLifecycle;

    public void SetPanelLifecycle(ModulePanelLifecycle lifecycle)
    {
        panelLifecycle = lifecycle;
        lifecycle.AddView(NotifyOpened, NotifyClosed);
    }

    protected void RegisterPanel(string panelName, GameObject panel)
    {
        if (panelLifecycle == null)
            throw new System.InvalidOperationException("View 尚未接入模块面板生命周期。");

        if (
            panelManager.TryRegisterPanel(
                panelName,
                panel,
                panelLifecycle.NotifyOpened,
                panelLifecycle.NotifyClosed
            )
        )
        {
            panelLifecycle.TrackPanel(() => panelManager.UnregisterPanel(panelName));
        }
    }

    protected void UnregisterPanel() => panelLifecycle.UnregisterPanels();
}
