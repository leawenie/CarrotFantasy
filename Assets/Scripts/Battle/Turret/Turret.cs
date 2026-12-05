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

    [Header("子物体引用")]
    [SerializeField]
    private GameObject attackRangeVisual;

    public void Init(int gridIndex, int turretId)
    {
        if (initialized)
            return;

        GridIndex = gridIndex;
        TurretLevel = 1;
        TurretId = turretId;
        Config = GameConfig.Tables.TbTurret.Get(turretId);
        Selected = false;

        initialized = true;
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
    }

    public void Demolish()
    {
        Rest();
        AssetProvider.Instance.Pool.Release(this.gameObject);
    }
}
