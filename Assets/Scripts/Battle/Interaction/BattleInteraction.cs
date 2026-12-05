using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class BattleInteraction : MonoBehaviour
{
    private bool initialized;

    private int gridLayerMask;
    private Camera rayCastCamera;
    private IReadOnlyList<int> canUseTurret;

    [Header("交互物体资源")]
    public Transform InteractionAssetRoot;
    private GameObject gridBuildPanel;

    public void Init(IReadOnlyList<int> canUseTurret)
    {
        if (initialized)
            return;
        if (canUseTurret == null)
            return;

        gridLayerMask = LayerMask.GetMask("Grid");
        rayCastCamera = Camera.main;
        this.canUseTurret = canUseTurret;

        InitAsset();

        initialized = true;
    }

    private void InitAsset()
    {
        //建造面板
        gridBuildPanel = GameObject.Instantiate(
            AssetProvider.Instance.GridBuildPrefab,
            InteractionAssetRoot,
            false
        );
        Canvas canvas = gridBuildPanel.GetComponent<Canvas>();
        if (canvas.renderMode == RenderMode.WorldSpace)
            gridBuildPanel.GetComponent<Canvas>().worldCamera = rayCastCamera;

        //根据关卡配置交互系统建造面板的按钮
        GridBuild gridBuild = gridBuildPanel.GetComponent<GridBuild>();
        gridBuild.UpdateBuildBtn(canUseTurret, BuildTurret);

        gridBuildPanel.SetActive(false);
    }

    void Update()
    {
        if (!initialized)
            return;
        CheckPlayerInput();
    }

    void LateUpdate()
    {
        UpdateCanBuild();
    }

    private void CheckPlayerInput()
    {
        CheckGridInteraction();
    }

    private void CheckGridInteraction()
    {
        if (Input.GetMouseButtonDown(1))
        {
            HandleRightClick(Input.mousePosition);
        }
    }

    #region 建造部分

    private GameObject lastBuildPanelTarget;
    private int currentBuildableGridIndex;

    public void HandleRightClick(Vector2 screenPosition)
    {
        Ray ray = rayCastCamera.ScreenPointToRay(screenPosition);

        RaycastHit2D obstacleHit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, gridLayerMask);
        if (obstacleHit.collider != null)
        {
            GameObject target = obstacleHit.collider.gameObject;
            GridItem gridItem = target.GetComponent<GridItem>();
            switch (gridItem.GridMark)
            {
                case cfg.GridMark.Buildalbe:
                    RightClickBuildalbe(gridItem, obstacleHit);
                    break;
                case cfg.GridMark.Unbuildable:
                    ShowCantBuildMark(gridItem);
                    break;
                case cfg.GridMark.ObstacleSet:
                    ShowCantBuildMark(gridItem);
                    break;
                case cfg.GridMark.Affected:
                    ShowCantBuildMark(gridItem);
                    break;
                case cfg.GridMark.RoadPoint:
                    ShowCantBuildMark(gridItem);
                    break;
            }
        }
    }

    private void ShowCantBuildMark(GridItem gridItem)
    {
        if (gridItem.GridMark == cfg.GridMark.Buildalbe)
            return;
        GameObject cantMark = gridItem.gameObject.transform.Find("CantBuild").gameObject;
        if (cantMark.activeSelf == false)
            StartCoroutine(SetActiveDuration(cantMark, true, 2));
    }

    private IEnumerator SetActiveDuration(
        GameObject go,
        bool active,
        float duration,
        bool scaleTimeAffected = true
    )
    {
        go.SetActive(active);
        if (scaleTimeAffected)
        {
            yield return new WaitForSeconds(duration);
        }
        else
        {
            yield return new WaitForSecondsRealtime(duration);
        }
        go.SetActive(!active);
    }

    private void RightClickBuildalbe(GridItem gridItem, RaycastHit2D obstacleHit)
    {
        if (gridItem.GridMark != cfg.GridMark.Buildalbe)
            return;

        if (lastBuildPanelTarget == obstacleHit.collider.gameObject)
        {
            currentBuildableGridIndex = -1;
            gridBuildPanel.SetActive(false);
        }
        else
        {
            Transform buildPanelRoot = gridItem.gameObject.transform.Find("TurretBuildRoot");

            gridBuildPanel.transform.position = buildPanelRoot.transform.position;
            gridBuildPanel.SetActive(true);
            lastBuildPanelTarget = gridItem.gameObject;
            currentBuildableGridIndex = gridItem.GridIndex;
        }
    }

    public void BuildTurret(int turretId)
    {
        if (currentBuildableGridIndex == -1)
            return;
        GridManager.Instance.BuildTurretInGrid(currentBuildableGridIndex, turretId);
    }

    private void UpdateCanBuild()
    {
        Dictionary<int, bool> paraDict = new();
        int playerCash = 1000;
        foreach (int turretId in canUseTurret)
        {
            cfg.TurretConfig config = GameConfig.Tables.TbTurret.Get(turretId);
            int buildCost = config.UpgradeCost[0];
            paraDict[turretId] = buildCost <= playerCash;
        }

        GridBuild gridBuild = gridBuildPanel.GetComponent<GridBuild>();
        gridBuild.UpdateCanBuild(paraDict);
    }

    #endregion
}
