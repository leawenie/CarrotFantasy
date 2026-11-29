using UnityEngine;

public sealed class MainPanel : View<MainPanelViewModel>
{
    private UnityEngine.UI.Button normalBtn;
    private GameObject mainPanel;

    ///在本模块绑定完成调用
    protected override void OnBound()
    {
        normalBtn = FindObject<UnityEngine.UI.Button>(
            "LobbyUI/MainPanel/btns/GameObject/normalMode_btn"
        );

        mainPanel = FindObject("LobbyUI/MainPanel");

        RegisterPanel(mainPanel.name, mainPanel);

        OpenPanel(mainPanel.name);
        BindBtns();
    }

    private void BindBtns()
    {
        normalBtn.onClick.AddListener(() => OpenPanel("NormalModePanel"));
    }

    protected override void OnUnbound()
    {
        normalBtn.onClick.RemoveAllListeners();
    }
}
