using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct GridData
{
    public int GridIndex;
    public cfg.GridMark GridMark;
    public bool HasObstacle;
    public bool HasTurret;
    public int TurretId;
    public int TurretLevel;
}

public class GridItem : MonoBehaviour
{
    private bool initialized = false;

    public int GridIndex { get; private set; }
    public cfg.GridMark GridMark { get; private set; }

    [SerializeField]
    private GameObject startHighLight;

    //清理流程，需要随格子被清理一起调用的方法
    private Action restAction;

    public void Init(int index, cfg.GridMark gridMark)
    {
        if (initialized)
            return;

        //处理子物体初始状态
        startHighLight.SetActive(false);

        GridIndex = index;
        GridMark = gridMark;
        ObstacleOccupancyCount = 0;

        initialized = true;
    }

    void Update()
    {
        if (!initialized)
            return;
    }

    //如果当前可以时可以建造的，那么显示，持续一段时间后消失，受加速影响
    public void StartHighLight()
    {
        if (!initialized || GridMark != cfg.GridMark.Buildalbe)
            return;
        StartCoroutine(DelayHighLight(3f));
    }

    private IEnumerator DelayHighLight(float delayTime)
    {
        startHighLight.SetActive(true);
        yield return new WaitForSeconds(delayTime);
        startHighLight.SetActive(false);
    }

    #region 处理处理格子数据

    //障碍物
    [SerializeField]
    private Transform obstacleRoot;
    public bool HasObstacle => Obstacle != null;
    public ObstacleItem Obstacle { get; private set; }

    public int ObstacleOccupancyCount { get; private set; }
    private readonly HashSet<GridItem> obstacleOccupiedGrids = new();

    private void AddObstacleOccupancyCount()
    {
        ObstacleOccupancyCount++;

        if (GridMark == cfg.GridMark.Buildalbe)
        {
            GridMark = cfg.GridMark.Affected;
            startHighLight.SetActive(false);
        }
    }

    private void SubObstacleOccupancyCount()
    {
        if (ObstacleOccupancyCount == 0)
            return;

        ObstacleOccupancyCount--;

        if (
            ObstacleOccupancyCount == 0
            && !HasObstacle
            && (GridMark == cfg.GridMark.ObstacleSet || GridMark == cfg.GridMark.Affected)
        )
        {
            GridMark = cfg.GridMark.Buildalbe;
        }
    }

    public void AddObstacle(int obstacleId)
    {
        if (!initialized || GridMark != cfg.GridMark.ObstacleSet || HasObstacle)
            return;

        GridManager gridManager = GridManager.Instance;
        cfg.ObstacleConfig config = GameConfig.Tables.TbObstacle.Get(obstacleId);
        var mapData = GameConfig.Tables.TbLevel.Get(gridManager.LevelId).LevelMapEditorData;
        int columns = mapData.GridColums;
        int rows = mapData.GridRows;
        int centerRow = GridIndex / columns;
        int centerCol = GridIndex % columns;

        GameObject instance = AssetProvider.Instance.Pool.Get(
            AssetProvider.Instance.ObstaclePrefab
        );
        instance.transform.SetParent(obstacleRoot, false);
        instance.transform.position = obstacleRoot.transform.position;

        ObstacleItem obstacleItem = instance.GetComponent<ObstacleItem>();
        obstacleItem.Init(obstacleId, OnObstacleRuined);
        Obstacle = obstacleItem;

        obstacleOccupiedGrids.Add(this);

        foreach (cfg.GridOffset offset in config.ObstacleAffctGridsOffset)
        {
            int row = centerRow - offset.Y;
            int col = centerCol + offset.X;

            if (row < 0 || row >= rows || col < 0 || col >= columns)
                continue;

            GridItem grid = gridManager.GetGridByIndex(row * columns + col);
            if (grid != null)
                obstacleOccupiedGrids.Add(grid);
        }

        foreach (GridItem grid in obstacleOccupiedGrids)
            grid.AddObstacleOccupancyCount();

        startHighLight.SetActive(false);
        instance.SetActive(true);
    }

    public void OnObstacleRuined()
    {
        Obstacle = null;

        foreach (GridItem grid in obstacleOccupiedGrids)
        {
            if (grid != null)
                grid.SubObstacleOccupancyCount();
        }

        obstacleOccupiedGrids.Clear();
    }

    private void TryRuinedObstacle()
    {
        if (Obstacle == null)
            return;

        Obstacle.Despawn();
    }

    //炮台
    [SerializeField]
    private Transform turretRoot;
    public bool HasTurret => Turret != null;
    public Turret Turret { get; private set; }

    //这里只是建造
    public bool TryBuildTurret(int turretId, FocusedTargetQuery tryGetFocusedTarget)
    {
        if (!initialized || GridMark != cfg.GridMark.Buildalbe || HasTurret)
            return false;

        if (
            !AssetProvider.Instance.TurretPrefabMap.TryGetValue(
                turretId,
                out System.Collections.Generic.List<GameObject> turretPrefabList
            )
        )
            throw new System.InvalidOperationException($"不存在Id为{turretId}的炮台预制体");

        GameObject turretPrefab = turretPrefabList[0]; //0是一级，即刚刚建造出来的样子
        GameObject instance = AssetProvider.Instance.Pool.Get(turretPrefab);
        instance.transform.SetParent(turretRoot, false);
        instance.transform.position = turretRoot.transform.position;
        Turret turret = instance.GetComponent<Turret>();
        turret.Init(GridIndex, turretId, tryGetFocusedTarget);

        Turret = turret;
        instance.SetActive(true);
        return true;
    }

    public bool TryUpgradeTurret()
    {
        if (!HasTurret)
            return false;
        int maxLevel = Turret.Config.UpgradeCost.Count;
        if (Turret.TurretLevel >= maxLevel)
            return false;

        Turret.Upgrade();
        return true;
    }

    public bool TryDemolishTurret()
    {
        if (Turret == null)
            return false;
        if (Turret.TurretLevel - 1 < 0)
            return false;
        Turret.Demolish();
        Turret = null;
        return true;
    }

    #endregion

    public void Rest()
    {
        TryDemolishTurret();
        TryRuinedObstacle();

        Action cleanup = restAction;
        restAction = null;
        initialized = false;
        ObstacleOccupancyCount = 0;
        cleanup?.Invoke();
    }

    public GridData GetGridData()
    {
        return new GridData
        {
            GridIndex = this.GridIndex,
            HasObstacle = this.HasObstacle,
            HasTurret = this.HasTurret,
            TurretId = this.Turret?.TurretId ?? -1,
            TurretLevel = this.Turret?.TurretLevel ?? -1,
            GridMark = this.GridMark,
        };
    }

#if UNITY_EDITOR
    public enum BuildMark
    {
        Buildalbe,
        Unbuildable,
        RoadPoint,
        ObstacleSet,
        Affected,
    }

    public BuildMark EditorBuildMark { get; set; }
    public int? EditorObstacleId { get; set; }
#endif
}
