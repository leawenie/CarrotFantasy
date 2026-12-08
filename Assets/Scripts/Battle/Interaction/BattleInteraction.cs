using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public sealed class BattleInteraction : MonoBehaviour
{
    private bool initialized;

    private int gridLayerMask;
    private Camera rayCastCamera;
    private int levelId;

    public bool CanInteraction { get; private set; }

    [Header("交互物体资源")]
    public Transform InteractionAssetRoot;
    private GameObject gridBuildPanel;
    private GameObject upgradePanel;

    public void Init(int levelId)
    {
        if (initialized)
            return;

        gridLayerMask = LayerMask.GetMask("Grid");
        rayCastCamera = Camera.main;
        this.levelId = levelId;
        CanInteraction = false;

        InitAsset();

        initialized = true;
    }

    public void SetCanInteraction(bool can)
    {
        CanInteraction = can;
    }

    private void InitAsset()
    {
        #region 建造面板

        gridBuildPanel = GameObject.Instantiate(
            AssetProvider.Instance.GridBuildPrefab,
            InteractionAssetRoot,
            false
        );
        if (gridBuildPanel.GetComponent<Canvas>().renderMode == RenderMode.WorldSpace)
            gridBuildPanel.GetComponent<Canvas>().worldCamera = rayCastCamera;

        //根据关卡配置交互系统建造面板的按钮
        GridBuild gridBuild = gridBuildPanel.GetComponent<GridBuild>();
        gridBuild.Init(levelId);
        gridBuild.UpdateBuildBtn(BuildTurret);

        gridBuildPanel.SetActive(false);

        #endregion

        #region 升级面板

        upgradePanel = GameObject.Instantiate(
            AssetProvider.Instance.UpgradePanelPrefab,
            InteractionAssetRoot,
            false
        );
        if (upgradePanel.GetComponent<Canvas>().renderMode == RenderMode.WorldSpace)
            upgradePanel.GetComponent<Canvas>().worldCamera = rayCastCamera;

        UpgradePanel upgradePanelScript = upgradePanel.GetComponent<UpgradePanel>();
        upgradePanelScript.BindUpgradeAndDemolishFunc(UpgradeTurret, DemolishTurret);

        upgradePanel.SetActive(false);
        #endregion
    }

    void Update()
    {
        if (!initialized || !CanInteraction)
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

    #region 升级部分

    private void HandleUpgradeTurret()
    {
        UpgradePanel upgradePanelScript = upgradePanel.GetComponent<UpgradePanel>();
        upgradePanelScript.ShowUpgradePanel();
    }

    public void UpgradeTurret()
    {
        if (!CanInteraction)
            return;
        if (GridManager.Instance.InteractionFocusGrid == null)
            return;
        if (GridManager.Instance.InteractionFocusGrid.Turret == null)
            return;
        GridManager.Instance.UpgradeTurret();
    }

    public void DemolishTurret()
    {
        if (!CanInteraction)
            return;
        if (GridManager.Instance.InteractionFocusGrid == null)
            return;
        if (GridManager.Instance.InteractionFocusGrid.Turret == null)
            return;
        GridManager.Instance.DemolishTurret();

        HideAndRestUpgradePanel();
        GridManager.Instance.SetInteractionFocusGrid(-1);
    }

    private void HideAndRestUpgradePanel()
    {
        UpgradePanel upgradePanelScript = upgradePanel.GetComponent<UpgradePanel>();
        upgradePanelScript.HideUpgradePanel();
    }

    #endregion

    #region 右键交互

    public void HandleRightClick(Vector2 screenPosition)
    {
        Ray ray = rayCastCamera.ScreenPointToRay(screenPosition);

        RaycastHit2D obstacleHit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, gridLayerMask);
        if (obstacleHit.collider != null)
        {
            GameObject target = obstacleHit.collider.gameObject;
            GridItem gridItem = target.GetComponent<GridItem>();

            if (GridManager.Instance.InteractionFocusGrid == gridItem)
            {
                GridManager.Instance.SetInteractionFocusGrid(-1);
                HideAndRestBuildPanel();
                HideAndRestUpgradePanel();
                return;
            }
            else
            {
                GridManager.Instance.SetInteractionFocusGrid(gridItem.GridIndex);
            }
            switch (gridItem.GridMark)
            {
                case cfg.GridMark.Buildalbe:
                    RightClickBuildalbe(obstacleHit);
                    break;
                case cfg.GridMark.Unbuildable:
                    ShowCantBuildMark();
                    break;
                case cfg.GridMark.ObstacleSet:
                    ShowCantBuildMark();
                    break;
                case cfg.GridMark.Affected:
                    ShowCantBuildMark();
                    break;
                case cfg.GridMark.RoadPoint:
                    ShowCantBuildMark();
                    break;
            }
        }
    }

    private void ShowCantBuildMark()
    {
        if (GridManager.Instance.InteractionFocusGrid.GridMark == cfg.GridMark.Buildalbe)
            return;
        GameObject cantMark = GridManager
            .Instance.InteractionFocusGrid.gameObject.transform.Find("CantBuild")
            .gameObject;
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

    private void RightClickBuildalbe(RaycastHit2D obstacleHit)
    {
        GridItem gridItem = GridManager.Instance.InteractionFocusGrid;
        if (gridItem.GridMark != cfg.GridMark.Buildalbe)
            return;

        if (gridItem.HasTurret)
        {
            HandleUpgradeTurret();
            gridBuildPanel.SetActive(false);
        }
        else
        {
            HandleBuildTurret(obstacleHit);
            upgradePanel.SetActive(false);
        }
    }

    #endregion

    #region 建造部分

    private void HandleBuildTurret(RaycastHit2D obstacleHit)
    {
        if (GridManager.Instance.InteractionFocusGrid == obstacleHit.collider.gameObject)
        {
            gridBuildPanel.SetActive(!gridBuildPanel.activeSelf);
        }
        else
        {
            Transform buildPanelRoot =
                GridManager.Instance.InteractionFocusGrid.gameObject.transform.Find(
                    "TurretBuildRoot"
                );

            gridBuildPanel.transform.position = buildPanelRoot.transform.position;
            gridBuildPanel.SetActive(true);
        }
    }

    public void BuildTurret(int turretId)
    {
        if (GridManager.Instance.InteractionFocusGrid == null)
            return;
        GridManager.Instance.BuildTurretInGrid(turretId);
        HideAndRestBuildPanel();
        GridManager.Instance.SetInteractionFocusGrid(-1);
    }

    private void HideAndRestBuildPanel()
    {
        gridBuildPanel.SetActive(false);
    }

    private void UpdateCanBuild()
    {
        GridBuild gridBuild = gridBuildPanel.GetComponent<GridBuild>();
        gridBuild.UpdateCanBuild();
    }

    #endregion
}
