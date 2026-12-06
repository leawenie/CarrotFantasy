using UnityEngine;

public class Turret : MonoBehaviour
{
    public int TurretId { get; private set; }
    public int TurretLevel { get; private set; }
    public cfg.TurretConfig Config { get; private set; }
    public int GridIndex { get; private set; }

    //自身逻辑
    public bool Selected;

    private bool initialized;

    private GameObject visualInstance;

    [Header("子物体引用")]
    [SerializeField]
    private GameObject attackRangeVisual;

    [SerializeField]
    private Transform visualRoot;

    public void Init(int gridIndex, int turretId)
    {
        if (initialized)
            return;

        GridIndex = gridIndex;
        TurretLevel = 1;
        TurretId = turretId;
        Config = GameConfig.Tables.TbTurret.Get(turretId);
        Selected = false;
        if (visualInstance != null)
            AssetProvider.Instance.Pool.Release(visualInstance);
        visualInstance = null;
        SetTurretVisual();

        initialized = true;
    }

    private void SetTurretVisual()
    {
        if (
            !AssetProvider.Instance.TurretPrefabMap.TryGetValue(
                TurretId,
                out System.Collections.Generic.List<GameObject> prefabList
            )
        )
            throw new System.InvalidOperationException($"不存在Id为{TurretId}的预制体配置");
        if (TurretLevel >= prefabList.Count)
            throw new System.ArgumentOutOfRangeException(nameof(TurretLevel));

        if (visualInstance != null)
            AssetProvider.Instance.Pool.Release(visualInstance);

        GameObject visual = AssetProvider.Instance.Pool.Get(prefabList[TurretLevel]);
        visual.transform.SetParent(visualRoot, false);
        visual.transform.position = visualRoot.transform.position;

        visual.SetActive(true);

        visualInstance = visual;
    }

    void LateUpdate()
    {
        if (!initialized)
            return;
        CheckAttackRangeShow();
    }

    private void CheckAttackRangeShow()
    {
        attackRangeVisual.SetActive(Selected);
    }

    public void Rest()
    {
        Selected = false;
        Config = null;
        TurretLevel = -1;
        GridIndex = -1;
        initialized = false;
    }

    public void Upgrade()
    {
        int maxLevel = Config.UpgradeCost.Count;
        if (TurretLevel >= maxLevel)
            return;

        TurretLevel++;
        SetTurretVisual();
    }

    public void Demolish()
    {
        Rest();
        AssetProvider.Instance.Pool.Release(this.gameObject);
    }
}
