using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public struct BattleInteractionEvent
{
    public BattleInteractionType InteractionType;
    public GridItem GridItem;
    public int PlayerGold;
    public int LevelId;
    public int TurretCurrentLevel;
}

public struct BuildRequsetArg
{
    public int GridIndex;
    public int TurretId;
}

public enum BattleInteractionType
{
    Cancel,
    GridBuild,
    GridUpgrade,
    CantBuild,
}

public sealed class BattleInteraction : MonoBehaviour
{
    private bool initialized;

    private Camera rayCastCamera;
    private int levelId;
    private LayerMask gridLayerMask;

    public bool CanInteraction { get; private set; }
    private IDisposable buildRequest;
    private IDisposable upgradeRequest;
    private IDisposable demolishRequest;

    private BattleSession session;

    public void Init(int levelId, BattleSession session)
    {
        if (initialized)
            return;

        this.session = session ?? throw new ArgumentNullException(nameof(session));

        rayCastCamera = Camera.main;
        this.levelId = levelId;
        CanInteraction = false;
        gridLayerMask = LayerMask.GetMask("Grid");

        buildRequest = EventBus.Global.Subscribe(
            BattleEventNames.BuildTurret,
            (BuildRequsetArg param) => BuildTurret(param)
        );
        upgradeRequest = EventBus.Global.Subscribe(
            BattleEventNames.UpgradeTurret,
            (int gridIndex) => UpgradeTurret(gridIndex)
        );
        demolishRequest = EventBus.Global.Subscribe(
            BattleEventNames.DemolishTurret,
            (int gridIndex) => DemolishTurret(gridIndex)
        );

        initialized = true;
    }

    public void SetCanInteraction(bool can)
    {
        if (CanInteraction == can)
            return;

        if (!can)
            ResetFocus();

        CanInteraction = can;
    }

    void Update()
    {
        if (!initialized || !CanInteraction)
            return;
        CheckPlayerInput();
    }

    void OnDestroy()
    {
        buildRequest?.Dispose();
        upgradeRequest?.Dispose();
        demolishRequest?.Dispose();
    }

    private void CheckPlayerInput()
    {
        CheckGridInteraction();
    }

    private void CheckGridInteraction()
    {
        if (
            Input.GetMouseButtonDown(0)
            && EventSystem.current
            && !EventSystem.current.IsPointerOverGameObject()
        )
        {
            ResetFocus();
        }
        if (
            Input.GetMouseButtonDown(1)
            && EventSystem.current
            && !EventSystem.current.IsPointerOverGameObject()
        )
        {
            HandleRightClick(Input.mousePosition);
        }
    }

    #region 升级部分

    public void UpgradeTurret(int gridIndex)
    {
        var grid = GridManager.Instance.InteractionFocusGrid;
        if (!CanInteraction || grid == null || grid.GridIndex != gridIndex)
            return;

        var turret = grid.Turret;
        if (turret == null)
            return;

        var costs = turret.Config.UpgradeCost;
        int currentLevel = turret.TurretLevel;

        if (currentLevel < 1 || currentLevel >= costs.Count)
            return;

        int cost = costs[currentLevel];

        if (!session.CanAfford(cost) || !grid.TryUpgradeTurret())
            return;

        session.SpendGold(cost);
        ResetFocus();
    }

    public void DemolishTurret(int gridIndex)
    {
        var grid = GridManager.Instance.InteractionFocusGrid;
        if (!CanInteraction || grid == null || grid.GridIndex != gridIndex)
            return;

        var turret = grid.Turret;
        if (turret == null)
            return;

        var refunds = turret.Config.DemolishCost;
        int levelIndex = turret.TurretLevel - 1;

        if (levelIndex < 0 || levelIndex >= refunds.Count)
            return;

        int refund = refunds[levelIndex];

        if (!grid.TryDemolishTurret())
            return;

        session.AddGold(refund);
        ResetFocus();
    }

    private void HandleUpgradeTurret()
    {
        BattleInteractionEvent data = new BattleInteractionEvent
        {
            GridItem = GridManager.Instance.InteractionFocusGrid,
            PlayerGold = session.PlayerGold,
            LevelId = levelId,
            InteractionType = BattleInteractionType.GridUpgrade,
            TurretCurrentLevel = GridManager.Instance.InteractionFocusGrid.Turret.TurretLevel,
        };
        EventBus.Global.Publish(BattleEventNames.InteractionBuild, data);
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

            if (
                GridManager.Instance.InteractionFocusGrid == gridItem
                || EventSystem.current && EventSystem.current.IsPointerOverGameObject()
            )
            {
                ResetFocus();
                return;
            }
            else
            {
                GridManager.Instance.SetInteractionFocusGrid(gridItem.GridIndex);
            }
            switch (GridManager.Instance.InteractionFocusGrid.GridMark)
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
        else
        {
            ResetFocus();
        }
    }

    private void ResetFocus()
    {
        GridManager.Instance.SetInteractionFocusGrid(-1);
        EventBus.Global.Publish(
            BattleEventNames.InteractionBuild,
            new BattleInteractionEvent { InteractionType = BattleInteractionType.Cancel }
        );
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
        ResetFocus();
    }

    private IEnumerator SetActiveDuration(
        GameObject go,
        bool active,
        float duration,
        bool scaleTimeAffected = true
    )
    {
        if (go == null)
            yield break;

        go.SetActive(active);
        if (scaleTimeAffected)
        {
            yield return new WaitForSeconds(duration);
        }
        else
        {
            yield return new WaitForSecondsRealtime(duration);
        }
        if (go != null)
        {
            go.SetActive(!active);
        }
    }

    private void RightClickBuildalbe(RaycastHit2D obstacleHit)
    {
        GridItem gridItem = GridManager.Instance.InteractionFocusGrid;
        if (gridItem.GridMark != cfg.GridMark.Buildalbe)
            return;

        if (gridItem.HasTurret)
        {
            HandleUpgradeTurret();
        }
        else
        {
            HandleBuildTurret();
        }
    }

    #endregion

    #region 建造部分

    private void HandleBuildTurret()
    {
        BattleInteractionEvent data = new BattleInteractionEvent
        {
            GridItem = GridManager.Instance.InteractionFocusGrid,
            PlayerGold = session.PlayerGold,
            LevelId = levelId,
            InteractionType = BattleInteractionType.GridBuild,
            TurretCurrentLevel = 0,
        };
        EventBus.Global.Publish(BattleEventNames.InteractionBuild, data);
    }

    public void BuildTurret(BuildRequsetArg request)
    {
        var grid = GridManager.Instance.InteractionFocusGrid;
        if (!CanInteraction || grid == null || grid.GridIndex != request.GridIndex)
            return;

        var tables = GameConfig.Tables;
        if (!tables.TbLevel.Get(levelId).CanUseTurrets.Contains(request.TurretId))
            return;

        var config = tables.TbTurret.Get(request.TurretId);
        int cost = config.UpgradeCost[0];

        if (!session.CanAfford(cost) || !grid.TryBuildTurret(request.TurretId))
            return;

        session.SpendGold(cost);
        ResetFocus();
    }

    #endregion
}
