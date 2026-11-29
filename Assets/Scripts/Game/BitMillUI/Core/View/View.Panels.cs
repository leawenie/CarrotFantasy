using UnityEngine;

/// <summary>
/// View.Panels
/// </summary>
/// <typeparam name="TViewModel"></typeparam>
public abstract partial class View<TViewModel>
    where TViewModel : class
{
    protected void RegisterPanel(string panelName, GameObject panel) =>
        panelManager.RegisterPanel(panelName, panel);

    protected void OpenPanel(string panelName) => panelManager.OpenPanel(panelName);

    protected void BackPanel() => panelManager.BackPanel();
}
