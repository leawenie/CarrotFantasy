using System;
using System.Collections;
using UnityEngine;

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
        hasTurret = false;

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

    public void AddObstacle(int obstacleId)
    {
        if (!initialized || GridMark != cfg.GridMark.ObstacleSet)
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
    }

    //炮台
    [SerializeField]
    private Transform turretRoot;
    private bool hasTurret;

    //这里只是建造
    public void AddTurret(int turretId)
    {
        if (!initialized || GridMark != cfg.GridMark.Buildalbe || hasTurret)
            return;

        // GameObject turretInstanceList =
        if (
            !AssetProvider.Instance.TurretPrefabMap.TryGetValue(
                turretId,
                out System.Collections.Generic.List<GameObject> turretPrefabList
            )
        )
            throw new System.InvalidOperationException($"不存在Id为{turretId}的炮台预制体");

        GameObject turretPrefab = turretPrefabList[0]; //0是一级，即刚刚建造出来的样子
        GameObject instance = GameObject.Instantiate(turretPrefab, turretRoot, false);

        hasTurret = true;
    }

    #endregion

    public void Rest()
    {
        Action cleanup = restAction;
        restAction = null;
        initialized = false;
        cleanup?.Invoke();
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
