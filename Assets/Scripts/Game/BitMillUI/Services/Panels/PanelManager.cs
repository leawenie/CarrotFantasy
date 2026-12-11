using System;
using System.Collections.Generic;
using UnityEngine;

public class PanelManager
{
    private System.Collections.Generic.Dictionary<string, GameObject> panelMap = new();
    private System.Collections.Generic.HashSet<GameObject> panelSet = new();
    private string currentPanelName;
    private string lastPanelName;

    public PanelManager()
    {
        currentPanelName = null;
        lastPanelName = null;
    }

    private System.Collections.Generic.Dictionary<string, Action> OnOpenCallbackMap = new();
    private System.Collections.Generic.Dictionary<string, Action> OnCloseCallbackMap = new();

    public void RegisterPanelCallbacks(string panelName, Action onOpen, Action onClose)
    {
        if (OnOpenCallbackMap.ContainsKey(panelName))
            throw new System.InvalidOperationException($"{panelName}已经绑定了OnOpen");
        if (OnCloseCallbackMap.ContainsKey(panelName))
            throw new System.InvalidOperationException($"{panelName}已经绑定了OnClose");

        OnOpenCallbackMap.Add(panelName, onOpen);
        OnCloseCallbackMap.Add(panelName, onClose);
    }

    public void UnregisterPanelCallbacks(string panelName)
    {
        if (!OnOpenCallbackMap.ContainsKey(panelName))
            throw new System.InvalidOperationException($"{panelName}未绑定OnOpen");
        if (!OnCloseCallbackMap.ContainsKey(panelName))
            throw new System.InvalidOperationException($"{panelName}未绑定OnClose");

        OnOpenCallbackMap.Remove(panelName);
        OnCloseCallbackMap.Remove(panelName);
    }

    public void RegisterPanel(string panelName, GameObject panel)
    {
        TryRegisterPanel(panelName, panel, null, null);
    }

    public bool TryRegisterPanel(string panelName, GameObject panel, Action onOpen, Action onClose)
    {
        if (string.IsNullOrWhiteSpace(panelName))
            throw new ArgumentException("面板名不能为空。", nameof(panelName));

        if (panel == null)
            throw new ArgumentNullException(nameof(panel));

        if (
            panelMap.ContainsKey(panelName)
            || OnOpenCallbackMap.ContainsKey(panelName)
            || OnCloseCallbackMap.ContainsKey(panelName)
        )
        {
            Debug.LogWarning($"面板名 '{panelName}' 已被使用。");
            return false;
        }

        if (panelSet.Contains(panel))
        {
            Debug.LogWarning($"面板对象 '{panel.name}' 已经被注册。");
            return false;
        }

        panelMap.Add(panelName, panel);
        panelSet.Add(panel);

        if (onOpen != null)
            OnOpenCallbackMap.Add(panelName, onOpen);

        if (onClose != null)
            OnCloseCallbackMap.Add(panelName, onClose);

        return true;
    }

    public void UnregisterPanel(string panelName)
    {
        if (!panelMap.TryGetValue(panelName, out GameObject panel))
            return;

        panelMap.Remove(panelName);
        panelSet.Remove(panel);
        OnOpenCallbackMap.Remove(panelName);
        OnCloseCallbackMap.Remove(panelName);

        if (currentPanelName == panelName)
            currentPanelName = null;

        if (lastPanelName == panelName)
            lastPanelName = null;
    }

    public void OpenPanel(string panelName)
    {
        SwitchPanel(panelName);
    }

    public void BackPanel()
    {
        if (lastPanelName == null)
            return;
        SwitchPanel(lastPanelName);
    }

    public void ClosePanel()
    {
        if (
            lastPanelName != null
            && panelMap.TryGetValue(lastPanelName, out GameObject previousPanel)
            && previousPanel != null
        )
        {
            if (OnCloseCallbackMap.TryGetValue(lastPanelName, out Action onClose))
                onClose?.Invoke();
            previousPanel.SetActive(false);
        }

        lastPanelName = currentPanelName;
        currentPanelName = null;
    }

    public void UnregisterAllPanel()
    {
        panelSet.Clear();
        panelMap.Clear();
        OnOpenCallbackMap.Clear();
        OnCloseCallbackMap.Clear();

        currentPanelName = null;
        lastPanelName = null;
    }

    private void SwitchPanel(string panelName)
    {
        if (
            string.IsNullOrWhiteSpace(panelName)
            || !panelMap.TryGetValue(panelName, out GameObject nextPanel)
            || nextPanel == null
        )
        {
            Debug.LogWarning($"不存在可打开的面板{panelName}");
            return;
        }

        if (currentPanelName == panelName)
            return;

        string previousPanelName = currentPanelName;

        if (
            previousPanelName != null
            && panelMap.TryGetValue(previousPanelName, out GameObject previousPanel)
            && previousPanel != null
        )
        {
            if (OnCloseCallbackMap.TryGetValue(previousPanelName, out Action onClose))
                onClose?.Invoke();
            previousPanel.SetActive(false);
        }

        lastPanelName = previousPanelName;
        currentPanelName = panelName;
        nextPanel.SetActive(true);

        if (OnOpenCallbackMap.TryGetValue(panelName, out Action onOpen))
            onOpen?.Invoke();
    }
}
