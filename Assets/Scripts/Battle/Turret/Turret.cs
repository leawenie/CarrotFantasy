using System;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;

public class Turret : MonoBehaviour
{
    public int TurretId { get; private set; }
    public int TurretLevel { get; private set; }
    public cfg.TurretConfig Config { get; private set; }
    public int GridIndex { get; private set; }

    //自身逻辑
    public bool Selected;

    //攻击相关
    private float attackTimer;
    private LayerMask attackLayer;
    private ContactFilter2D filter = new ContactFilter2D();
    List<Collider2D> results = new();

    private bool initialized;

    private GameObject visualInstance;

    [Header("子物体引用")]
    [SerializeField]
    private GameObject attackRangeVisual;

    [SerializeField]
    private Transform visualRoot;

    private Collider2D targetCollider;
    private IDamagable target;
    private Transform targetTransform;
    private int targetSpawnVersion;

    private Transform aimPivot;
    private Transform firePoint;

    private Animator animator;
    private static readonly int AttackTrigger = Animator.StringToHash("Attack");

    public void Init(int gridIndex, int turretId)
    {
        if (initialized)
            return;

        GridIndex = gridIndex;
        TurretLevel = 1;
        TurretId = turretId;
        Config = GameConfig.Tables.TbTurret.Get(turretId);
        Selected = false;

        attackLayer = LayerMask.GetMask("Monster");
        filter.SetLayerMask(attackLayer);
        results.Clear();
        attackTimer = 0f;

        if (visualInstance != null)
            AssetProvider.Instance.Pool.Release(visualInstance);
        visualInstance = null;
        SetTurretVisual();

        initialized = true;
    }

    protected void SetRuntimeAnimationController()
    {
        if (
            !AssetProvider.Instance.TurretRuntimeAnimationControllerMap.TryGetValue(
                TurretId,
                out List<RuntimeAnimatorController> controllerList
            )
            || controllerList.Count < TurretLevel
        )
            throw new InvalidOperationException($"炮台{TurretId}没有配置动画控制器");
        RuntimeAnimatorController runtimeAnimatorController = controllerList[TurretLevel - 1];
        animator.runtimeAnimatorController = runtimeAnimatorController;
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

        animator = visual.GetComponentInChildren<Animator>();
        visual.SetActive(true);

        visualInstance = visual;

        Transform turretRoot = visual.transform.Find("TurretRoot");
        aimPivot = turretRoot != null ? turretRoot : visual.transform.Find("Turret");

        firePoint =
            turretRoot != null ? turretRoot.Find("Turret/FirePos") : aimPivot?.Find("FirePos");
        SetRuntimeAnimationController();
    }

    void Update()
    {
        if (!initialized || Time.timeScale <= 0)
            return;
        attackTimer = Mathf.Clamp(attackTimer + Time.deltaTime, 0, Config.AttackInterval + 1);

        float range = Config.AttackRange[TurretLevel - 1];
        if (!IsTargetValid(range) && !TryAcquireTarget(range))
            return;

        LookAtTarget();

        if (attackTimer >= Config.AttackInterval)
            Attack();
    }

    private bool IsTargetValid(float range)
    {
        if (
            targetCollider == null
            || !targetCollider.isActiveAndEnabled
            || targetTransform == null
            || (target as UnityEngine.Object) == null
            || !target.GetIsAlive()
            || target.GetSpawnVersion() != targetSpawnVersion
        )
        {
            return false;
        }

        Vector2 origin = transform.position;
        Vector2 offset = targetCollider.ClosestPoint(origin) - origin;
        return offset.sqrMagnitude <= range * range;
    }

    private bool TryAcquireTarget(float range)
    {
        ClearTarget();

        int count = Physics2D.OverlapCircle(transform.position, range, filter, results);
        for (int i = 0; i < count; i++)
        {
            Collider2D candidate = results[i];
            if (candidate == null || !candidate.isActiveAndEnabled)
                continue;

            var damageable = candidate.GetComponentInParent<IDamagable>();
            if (damageable == null || !damageable.GetIsAlive())
                continue;

            Transform aimTarget = damageable.GetTransform();
            if (aimTarget == null)
                continue;

            targetCollider = candidate;
            target = damageable;
            targetTransform = aimTarget;
            targetSpawnVersion = damageable.GetSpawnVersion();
            break;
        }

        results.Clear();
        return targetCollider != null;
    }

    private void ClearTarget()
    {
        targetCollider = null;
        target = null;
        targetTransform = null;
        targetSpawnVersion = 0;
    }

    private void LookAtTarget()
    {
        if (aimPivot == null)
            return;

        Vector2 direction = targetTransform.position - aimPivot.position;
        if (direction.sqrMagnitude <= 0.000001f)
            return;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        aimPivot.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void Attack()
    {
        var assets = AssetProvider.Instance;
        if (!assets.BulletPrefabMap.TryGetValue(TurretId, out GameObject prefab))
            throw new InvalidOperationException($"炮台{TurretId}未配置子弹");

        int levelIndex = TurretLevel - 1;
        GameObject instance = assets.Pool.Get(prefab);
        instance.transform.SetParent(assets.BulletRoot, false);

        instance
            .GetComponent<Bullet>()
            .Init(
                targetSpawnVersion,
                target,
                Config.AttackVal[levelIndex],
                Config.BulletSpeed[levelIndex],
                firePoint != null ? firePoint : transform,
                TurretLevel
            );

        instance.SetActive(true);
        attackTimer = 0f;

        if (animator != null && animator.runtimeAnimatorController != null)
            animator.SetTrigger(AttackTrigger);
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
        results.Clear();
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
