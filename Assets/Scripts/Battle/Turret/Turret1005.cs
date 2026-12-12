using System;
using System.Collections.Generic;
using UnityEngine;

public class Turret1005 : Turret
{
    private const int MaxSpreadCount = 3;

    private readonly List<Collider2D> hits = new();
    private readonly HashSet<IDamagable> selected = new();
    private readonly List<(IDamagable Unit, int Version)> chain = new();
    private readonly List<Vector3> hitPositions = new();

    protected override void LookAtTarget() { }

    protected override void DealAttackDamage()
    {
        int levelIndex = TurretLevel - 1;
        float range = Config.AttackRange[levelIndex];
        int damage = Config.AttackVal[levelIndex];

        selected.Clear();
        chain.Clear();
        hitPositions.Clear();

        ContactFilter2D chainFilter = filter;
        chainFilter.useTriggers = true;
        chainFilter.SetLayerMask(LayerMask.GetMask("Monster", "Obstacle"));

        Vector3 muzzle = firePoint != null ? firePoint.position : transform.position;
        Vector2 origin = transform.position;

        for (int i = 0; i < MaxSpreadCount; i++)
        {
            bool useFocus =
                i == 0
                && IsFocusLocked
                && (target as UnityEngine.Object) != null
                && target.GetIsAlive()
                && target.GetSpawnVersion() == targetSpawnVersion;

            IDamagable next = useFocus ? target : FindNextTarget(origin, range, chainFilter);
            if (next == null)
                break;

            Vector3 hitPosition = next.GetTransform().position;

            selected.Add(next);
            chain.Add((next, next.GetSpawnVersion()));
            hitPositions.Add(hitPosition);

            origin = hitPosition;
        }

        if (chain.Count == 0)
            return;

        PlayLightning(muzzle);

        foreach (var hit in chain)
        {
            if (
                (hit.Unit as UnityEngine.Object) != null
                && hit.Unit.GetIsAlive()
                && hit.Unit.GetSpawnVersion() == hit.Version
            )
            {
                hit.Unit.TakeDamage(damage);
            }
        }
    }

    private IDamagable FindNextTarget(Vector2 origin, float range, ContactFilter2D chainFilter)
    {
        hits.Clear();
        int count = Physics2D.OverlapCircle(origin, range, chainFilter, hits);

        IDamagable nearest = null;
        float nearestDistance = float.PositiveInfinity;

        for (int i = 0; i < count; i++)
        {
            Collider2D collider = hits[i];
            if (collider == null)
                continue;

            IDamagable unit = collider.GetComponentInParent<IDamagable>();
            if (
                (unit as UnityEngine.Object) == null
                || !unit.GetIsAlive()
                || selected.Contains(unit)
            )
            {
                continue;
            }

            float distance = (collider.ClosestPoint(origin) - origin).sqrMagnitude;
            if (distance >= nearestDistance)
                continue;

            nearest = unit;
            nearestDistance = distance;
        }

        return nearest;
    }

    private void PlayLightning(Vector3 muzzle)
    {
        var assets = AssetProvider.Instance;
        if (!assets.BulletPrefabMap.TryGetValue(TurretId, out GameObject prefab))
            throw new InvalidOperationException($"炮台 {TurretId} 未配置电弧预制体");

        GameObject instance = assets.Pool.Get(prefab);
        instance.transform.SetParent(assets.BulletRoot, false);
        instance.SetActive(true);
        instance.GetComponent<Bullet1005>().SetTargets(muzzle, hitPositions);
    }
}
