using System;
using UnityEngine;

public class Turret1004 : Turret
{
    private Bullet1004 activeBullet;
    private int activeFlightVersion;

    protected override bool CanFire()
    {
        return activeBullet == null
            || !activeBullet.gameObject.activeInHierarchy
            || activeBullet.FlightVersion != activeFlightVersion;
    }

    protected override void DealAttackDamage()
    {
        var assets = AssetProvider.Instance;
        if (!assets.BulletPrefabMap.TryGetValue(TurretId, out GameObject prefab))
            throw new InvalidOperationException($"炮台{TurretId}未配置子弹");

        int levelIndex = TurretLevel - 1;
        GameObject instance = assets.Pool.Get(prefab);
        instance.transform.SetParent(assets.BulletRoot, false);

        Bullet bullet = instance.GetComponent<Bullet>();
        bullet.Init(
            targetSpawnVersion,
            target,
            Config.AttackVal[levelIndex],
            Config.BulletSpeed[levelIndex],
            firePoint != null ? firePoint : transform,
            TurretLevel,
            Config.AttackRange[TurretLevel - 1]
        );

        activeBullet = bullet as Bullet1004;
        activeFlightVersion = activeBullet.FlightVersion;

        instance.SetActive(true);
    }

    protected override void LookAtTarget() { }
}
