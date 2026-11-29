using UnityEngine;

public class NormalModePanel : View<NormalModePanelViewModel>
{
    private GameObject normalModePanel;

    private UnityEngine.UI.Button returnBtn;

    ///在本模块绑定完成调用
    protected override void OnBound()
    {
        normalModePanel = FindObject("LobbyUI/NormalModePanel");
        returnBtn = FindObject<UnityEngine.UI.Button>("LobbyUI/NormalModePanel/btns/return_btn");

        RegisterPanel(normalModePanel.name, normalModePanel);

        BindBtns();
    }

    private void BindBtns()
    {
        returnBtn.onClick.AddListener(() => BackPanel());
    }

    protected override void OnUnbound()
    {
        returnBtn.onClick.RemoveAllListeners();
    }
}
