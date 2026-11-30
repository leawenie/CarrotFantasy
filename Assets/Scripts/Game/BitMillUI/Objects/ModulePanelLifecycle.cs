using System;
using System.Collections.Generic;

public sealed class ModulePanelLifecycle
{
    private readonly List<Action> opened = new();
    private readonly List<Action> closed = new();
    private readonly List<Action> unregisterPanels = new();

    public void AddView(Action onOpen, Action onClose)
    {
        opened.Add(onOpen);
        closed.Add(onClose);
    }

    public void NotifyOpened()
    {
        foreach (Action notify in opened)
            notify();
    }

    public void NotifyClosed()
    {
        for (int i = closed.Count - 1; i >= 0; i--)
            closed[i]();
    }

    public void TrackPanel(Action unregister)
    {
        unregisterPanels.Add(unregister);
    }

    public void UnregisterPanels()
    {
        for (int i = unregisterPanels.Count - 1; i >= 0; i--)
            unregisterPanels[i]();

        unregisterPanels.Clear();
    }
}
