using UnityEditor.Networking.PlayerConnection;
using UnityEngine;

public class NormalModePanel : View<NormalModePanelViewModel>
{
    private GameObject normalModePanel;

    private UnityEngine.UI.Button returnBtn;

    //Content
    private GameObject mapContent;
    private GameObject levelContent;

    ///在本模块绑定完成调用
    protected override void OnBound()
    {
        normalModePanel = FindObject("LobbyUI/NormalModePanel");
        returnBtn = FindObject<UnityEngine.UI.Button>("LobbyUI/NormalModePanel/btns/return_btn");

        //Content
        mapContent = FindObject("LobbyUI/NormalModePanel/MapContent");
        levelContent = FindObject("LobbyUI/NormalModePanel/LevelContent");

        RegisterPanel("NormalModePanel", normalModePanel);

        BindBtns();
        BindConnect();
    }

    private void BindConnect()
    {
        Connect<NormalModeContent, string>(
            (NormalModeContent model) => model.currentContent,
            SwitchContent
        );
    }

    private void BindBtns()
    {
        returnBtn.onClick.AddListener(OnReturnBtnClick);
    }

    protected override void OnUnbound()
    {
        returnBtn.onClick.RemoveAllListeners();
    }

    private void OnReturnBtnClick()
    {
        NormalModeContent model = ViewModel.GetModel<NormalModeContent>();
        if (model.currentContent.Value == "LevelContent")
        {
            model.currentContent.Value = "MapContent";
        }
        else
        {
            BackPanel();
        }
    }

    public void SwitchContent(string newContentName, string oldContentName)
    {
        mapContent.SetActive(newContentName == mapContent.name);
        levelContent.SetActive(newContentName == levelContent.name);
    }
}
