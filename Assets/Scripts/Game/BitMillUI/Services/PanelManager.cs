using System.Collections.Generic;
using UnityEngine;

public class PanelManager
{
    private System.Collections.Generic.Dictionary<string, GameObject> panelMap = new();
    private System.Collections.Generic.HashSet<GameObject> panelSet = new();
    private GameObject currentShowPanel;
    private GameObject lastShowPanel;

    public PanelManager()
    {
        currentShowPanel = null;
        lastShowPanel = null;
    }

    public void RegisterPanel(string panelName, GameObject panel)
    {
        if (!panelSet.Add(panel))
        {
            Debug.LogWarning($"该面板已经被注册");
            return;
        }
        if (!panelMap.TryAdd(panelName, panel))
        {
            Debug.LogWarning($"{panelName}这个面板名字已被使用");
        }
    }

    public void OpenPanel(string panelName)
    {
        if (!panelMap.TryGetValue(panelName, out GameObject panel))
        {
            Debug.LogWarning($"不存在名为{panelName}的面板");
            return;
        }
        if (currentShowPanel != null)
            currentShowPanel.SetActive(false);
        lastShowPanel = currentShowPanel;
        currentShowPanel = panel;
        panel.SetActive(true);
    }

    public void BackPanel()
    {
        if (lastShowPanel != null && currentShowPanel != null && currentShowPanel != lastShowPanel)
        {
            currentShowPanel.SetActive(false);
            lastShowPanel.SetActive(true);

            GameObject panel = currentShowPanel;
            currentShowPanel = lastShowPanel;
            lastShowPanel = panel;
        }
    }

    public void UnregisterAllPanel()
    {
        panelSet.Clear();
        panelMap.Clear();
        lastShowPanel = null;
        currentShowPanel = null;
    }
}
