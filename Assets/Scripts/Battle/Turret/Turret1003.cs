using System;
using System.Collections.Generic;
using UnityEngine;

public class Turret1003 : Turret
{
    private readonly List<Collider2D> hits = new();
    private readonly Dictionary<IDamagable, int> hitTargets = new();

    protected override void LookAtTarget() { }

    protected override void DealAttackDamage()
    {
        int levelIndex = TurretLevel - 1;
        float range = Config.AttackRange[levelIndex];
        int damage = Config.AttackVal[levelIndex];

        hits.Clear();
        hitTargets.Clear();

        ContactFilter2D aoeFilter = filter;
        aoeFilter.SetLayerMask(LayerMask.GetMask("Monster", "Obstacle"));

        int hitCount = Physics2D.OverlapCircle(transform.position, range, aoeFilter, hits);

        for (int i = 0; i < hitCount; i++)
        {
            IDamagable unit = hits[i].GetComponentInParent<IDamagable>();
            if ((unit as UnityEngine.Object) == null || !unit.GetIsAlive())
                continue;

            hitTargets.TryAdd(unit, unit.GetSpawnVersion());
        }

        foreach (var hit in hitTargets)
        {
            IDamagable unit = hit.Key;
            if (
                (unit as UnityEngine.Object) == null
                || !unit.GetIsAlive()
                || unit.GetSpawnVersion() != hit.Value
            )
                continue;

            unit.TakeDamage(damage);
        }

        if (IsFocusLocked && target is ObstacleItem obstacle && obstacle != null)
        {
            hitTargets.TryAdd(obstacle, targetSpawnVersion);
        }

        hits.Clear();
        hitTargets.Clear();

        var assets = AssetProvider.Instance;
        if (!assets.BulletPrefabMap.TryGetValue(TurretId, out GameObject prefab))
            throw new InvalidOperationException($"炮台{TurretId}未配置子弹");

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
                TurretLevel,
                Config.AttackRange[TurretLevel - 1]
            );

        instance.SetActive(true);
    }
}
