using cfg;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class MapContent : View<NormalModePanelViewModel>
{
    private GameObject mapItemTmp;
    private bool contentInitialized = false; //map列表是否生成
    private System.Collections.Generic.Dictionary<string, Sprite> mapItemImgMap = new();

    private UnityEngine.UI.Button goPreviousLevelBtn;
    private UnityEngine.UI.Button goNextLevelBtn;
    private ScrollDragHandle dragHandle;

    protected override void OnBound()
    {
        InitImgMap();
        GetGameObjects();

        BindBtns();
        BindConnects();
    }

    protected override void OnUnbound()
    {
        goNextLevelBtn.onClick.RemoveAllListeners();
        goPreviousLevelBtn.onClick.RemoveAllListeners();
    }

    private void InitImgMap()
    {
        foreach (Sprite sprite in Resources.LoadAll<Sprite>("Images/Chapter"))
        {
            if (!mapItemImgMap.TryAdd(sprite.name, sprite))
            {
                Debug.LogWarning("Assets/Resources/Images/Chapter路径存在重名图片");
            }
        }
    }

    private void BindConnects()
    {
        dragHandle.OnPageChanged += OnScrollRectPageChanged;
    }

    private void OnScrollRectPageChanged(int currentPageIndex, int previousPageIndex)
    {
        if (currentPageIndex >= GameConfig.Tables.TbMap.DataList.Count - 1)
        {
            goNextLevelBtn.GetComponent<UnityEngine.UI.Image>().color = new Color32(
                123,
                123,
                123,
                136
            );
            goNextLevelBtn.interactable = false;
        }
        else if (currentPageIndex == 0)
        {
            goPreviousLevelBtn.GetComponent<UnityEngine.UI.Image>().color = new Color32(
                123,
                123,
                123,
                136
            );
            goPreviousLevelBtn.interactable = false;
        }
        else
        {
            goNextLevelBtn.GetComponent<UnityEngine.UI.Image>().color = new Color32(
                255,
                255,
                255,
                255
            );
            goPreviousLevelBtn.GetComponent<UnityEngine.UI.Image>().color = new Color32(
                255,
                255,
                255,
                255
            );
        }
        goNextLevelBtn.interactable = true;
        goPreviousLevelBtn.interactable = true;
    }

    private void BindBtns()
    {
        goNextLevelBtn.onClick.RemoveAllListeners();
        goPreviousLevelBtn.onClick.RemoveAllListeners();
        goNextLevelBtn.onClick.AddListener(() => dragHandle.NextPage());
        goPreviousLevelBtn.onClick.AddListener(() => dragHandle.PreviousPage());
    }

    private void GetGameObjects()
    {
        dragHandle = FindObject<ScrollDragHandle>("LobbyUI/NormalModePanel/MapContent");

        mapItemTmp = FindObject("LobbyUI/NormalModePanel/MapContent/Viewport/Content/MapItemTmp");
        goPreviousLevelBtn = FindObject<UnityEngine.UI.Button>(
            "LobbyUI/NormalModePanel/MapContent/left_btn"
        );
        goNextLevelBtn = FindObject<UnityEngine.UI.Button>(
            "LobbyUI/NormalModePanel/MapContent/right_btn"
        );
    }

    protected override void OnOpen()
    {
        InitializedMapContent();
        FindObject<ScrollDragHandle>("LobbyUI/NormalModePanel/MapContent")
            .SetPagePosition(GameConfig.Tables.TbMap.DataList.Count);

        OnScrollRectPageChanged(0, 0);
    }

    private void InitializedMapContent()
    {
        if (contentInitialized)
            return;

        foreach (cfg.MapConfig config in GameConfig.Tables.TbMap.DataList)
        {
            GameObject item = GameObject.Instantiate(
                mapItemTmp,
                mapItemTmp.transform.parent,
                false
            );

            UnityEngine.UI.Image img = item.GetComponent<UnityEngine.UI.Image>();
            UnityEngine.UI.Button btn = item.GetComponent<UnityEngine.UI.Button>();
            UnityEngine.UI.Image titleImg = item
                .transform.Find("title")
                .GetComponent<UnityEngine.UI.Image>();

            img.sprite = mapItemImgMap[config.MapCoverIcon];
            titleImg.sprite = mapItemImgMap[config.MapInfoIcon];

            btn.onClick.RemoveAllListeners();
            int mapId = config.MapId;
            btn.onClick.AddListener(() => OnMapItemClick(mapId));

            item.SetActive(true);
        }

        contentInitialized = true;
    }

    private void OnMapItemClick(int mapId)
    {
        ViewModel.GetModel<LevelContentData>().selectedMapId.Value = mapId;
        ViewModel.GetModel<NormalModeContent>().currentContent.Value = "LevelContent";
    }
}
