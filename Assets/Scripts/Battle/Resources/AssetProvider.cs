using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class AssetProvider : MonoBehaviour
{
    private static AssetProvider _instance;
    public static AssetProvider Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.Find("AssetProvider").GetComponent<AssetProvider>();
            }
            return _instance;
        }
    }

    private void Awake()
    {
        _instance = this;
    }

    [Header("地图生成部分")]
    public GameObject GridPrefab;
    public Transform GridRoot;
    public Transform PathRoot;
    public SpriteRenderer MapBackground;
    public SpriteRenderer RoadBackground;

    [SerializeField]
    public System.Collections.Generic.Dictionary<int, List<Sprite>> spriteMap = new();

    [Header("障碍物部分")]
    public GameObject ObstaclePrefab;
    private System.Collections.Generic.Dictionary<string, Sprite> obstacleIconMap = new();
    private bool obstacleIconInitialized;

    private void InitObstacleIconMap()
    {
        if (obstacleIconInitialized)
            return;
        foreach (Sprite sprite in Resources.LoadAll<Sprite>("Images/Obstacle"))
        {
            obstacleIconMap.Add(sprite.name, sprite);
        }
        obstacleIconInitialized = true;
    }

    public bool GetObstalceIcon(string iconName, out Sprite sprite)
    {
        if (!obstacleIconInitialized)
            InitObstacleIconMap();
        return obstacleIconMap.TryGetValue(iconName, out sprite);
    }

    [Header("对象池部分")]
    private ObjectPool _pool;
    public ObjectPool Pool
    {
        get
        {
            if (_pool == null)
                _pool = new ObjectPool(transform);
            return _pool;
        }
    }

    [Header("建造部分")]
    public GameObject GridBuildPrefab;

    [SerializeField]
    public System.Collections.Generic.Dictionary<
        int,
        System.Collections.Generic.List<GameObject>
    > TurretPrefabMap;

    public GameObject RoadPathStartPrefab;
    public GameObject CarrotPrefab;

    private System.Collections.Generic.Dictionary<string, Sprite> turretBuildIconMap = new();
    private bool turretBuildIconInitialized;

    private void InitTurretBuildIconMap()
    {
        if (turretBuildIconInitialized)
            return;
        foreach (Sprite sprite in Resources.LoadAll<Sprite>("Images/Turret/BuildIcon"))
        {
            turretBuildIconMap.Add(sprite.name, sprite);
        }
        turretBuildIconInitialized = true;
    }

    public bool GetTurretBuildIcon(string iconName, out Sprite sprite)
    {
        if (!turretBuildIconInitialized)
            InitTurretBuildIconMap();
        return turretBuildIconMap.TryGetValue(iconName, out sprite);
    }

    [Header("升级部分")]
    public GameObject UpgradePanelPrefab;

    [Header("怪物部分")]
    [SerializeField]
    public System.Collections.Generic.Dictionary<int, GameObject> MonsterPrefabMap;
    public Transform MonsterRoot;

    [Header("炮台部分")]
    [SerializeField]
    public System.Collections.Generic.Dictionary<int, GameObject> BulletPrefabMap;
    public Transform BulletRoot;

    [SerializeField]
    public System.Collections.Generic.Dictionary<
        int,
        List<RuntimeAnimatorController>
    > TurretRuntimeAnimationControllerMap;

    public List<Sprite> UpgradeButtonIcon;
}
