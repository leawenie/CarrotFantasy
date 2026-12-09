using System;
using System.Collections;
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
        HasObstacle = false;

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
    public bool HasObstacle;

    public void AddObstacle(int obstacleId)
    {
        if (!initialized || GridMark != cfg.GridMark.ObstacleSet || HasObstacle)
            return;

        startHighLight.SetActive(false);

        GameObject obstacle = AssetProvider.Instance.Pool.Get(
            AssetProvider.Instance.ObstaclePrefab
        );

        obstacle.transform.SetParent(obstacleRoot, false);
        ObstacleItem obstacleItem = obstacle.GetComponent<ObstacleItem>();
        obstacleItem.Init(obstacleId);
        restAction += () =>
        {
            AssetProvider.Instance.Pool.Release(obstacle);
            obstacleItem.Rest();
        };
        obstacle.SetActive(true);
        HasObstacle = true;
    }

    //炮台
    [SerializeField]
    private Transform turretRoot;
    public bool HasTurret => Turret != null;
    public Turret Turret { get; private set; }

    //这里只是建造
    public bool TryBuildTurret(int turretId)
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
        turret.Init(GridIndex, turretId);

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

        Action cleanup = restAction;
        restAction = null;
        initialized = false;
        cleanup?.Invoke();
    }

    public GridData GetGridData()
    {
        return new GridData
        {
            GridIndex = this.GridIndex,
            HasObstacle = this.HasObstacle,
            HasTurret = this.HasObstacle,
            TurretId = this.Turret.TurretId,
            TurretLevel = this.Turret.TurretLevel,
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
