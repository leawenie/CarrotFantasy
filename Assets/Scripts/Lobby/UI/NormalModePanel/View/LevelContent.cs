using TMPro;
using UnityEngine;

public class LevelContent : View<NormalModePanelViewModel>
{
    private GameObject levelItemTmp;
    private TextMeshProUGUI waveTxt;
    private ScrollDragHandle dragHandle;

    private System.Collections.Generic.Dictionary<string, Sprite> levelItemImgMap = new();
    private System.Collections.Generic.List<GameObject> createdLevelItems = new();
    private int canUseItemIdx = 0;

    private int currentMapId = 0;

    protected override void OnBound()
    {
        GetObjects();
        InitImgMap();

        BindConnects();
    }

    protected override void OnUnbound()
    {
        if (dragHandle)
            dragHandle.OnPageChanged -= OnScrollRectPageChanged;
    }

    private void InitImgMap()
    {
        foreach (Sprite sprite in Resources.LoadAll<Sprite>("Images/Level"))
        {
            if (!levelItemImgMap.TryAdd(sprite.name, sprite))
            {
                Debug.LogWarning("Assets/Resources/Images/Chapter路径存在重名图片");
            }
        }
    }

    private void BindConnects()
    {
        Connect<LevelContentData, int>(
            (LevelContentData data) => data.selectedMapId,
            UpdateSelectedMapId
        );

        Connect<NormalModeContent, string>(
            (NormalModeContent model) => model.currentContent,
            SwitchContent
        );

        dragHandle.OnPageChanged += OnScrollRectPageChanged;
    }

    private void OnScrollRectPageChanged(int currentPageIndex, int previousPageIndex)
    {
        cfg.MapConfig mapConfig = GameConfig.Tables.TbMap.Get(currentMapId);
        int levelId = mapConfig.LevelList[currentPageIndex];
        // int waveCount = GameConfig.Tables.TbLevel.Get(levelId).Wave.Count;
        // waveTxt.text = waveCount.ToString();
    }

    private void GetObjects()
    {
        levelItemTmp = FindObject(
            "LobbyUI/NormalModePanel/LevelContent/Viewport/Content/LevelItemTmp"
        );
        waveTxt = FindObject<TextMeshProUGUI>(
            "LobbyUI/NormalModePanel/LevelContent/waveInfo/waveCount"
        );
        dragHandle = FindObject<ScrollDragHandle>("LobbyUI/NormalModePanel/LevelContent");
    }

    public void SwitchContent(string newContentName, string oldContentName)
    {
        if (newContentName == "LevelContent")
            dragHandle.RestScrollRectHorizontalNormalizedPosition();
    }

    public void UpdateSelectedMapId(int newMapId, int oldMapId)
    {
        if (newMapId == currentMapId)
            return;
        currentMapId = newMapId;
        canUseItemIdx = 0;
        cfg.MapConfig config = GameConfig.Tables.TbMap.Get(newMapId);
        foreach (int levelId in config.LevelList)
        {
            cfg.LevelConfig levelConfig = GameConfig.Tables.TbLevel.Get(levelId);
            string coverIcon = levelConfig.LevelCoverIcon;

            GameObject item = null;
            if (canUseItemIdx < createdLevelItems.Count)
            {
                item = createdLevelItems[canUseItemIdx];
            }
            else
            {
                item = GameObject.Instantiate(levelItemTmp, levelItemTmp.transform.parent, false);
                createdLevelItems.Add(item);
            }
            UnityEngine.UI.Image img = item.GetComponent<UnityEngine.UI.Image>();
            UnityEngine.UI.Button btn = item.GetComponent<UnityEngine.UI.Button>();

            img.sprite = levelItemImgMap[coverIcon];

            int id = levelId;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => LobbyController.Instance.StartBattle(id));

            item.SetActive(true);
            canUseItemIdx++;
        }

        dragHandle.SetPagePosition(config.LevelList.Count);
        OnScrollRectPageChanged(0, -1);
    }
}
