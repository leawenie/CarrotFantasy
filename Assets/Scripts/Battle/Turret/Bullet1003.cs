using System.Collections;
using UnityEngine;

public class Bullet1003 : Bullet
{
    [SerializeField, Min(0f)]
    private float lifetime = 0.35f;

    protected override void OnEnable()
    {
        base.OnEnable();
        StartCoroutine(DespawnAfterLifetime());
    }

    // 范围伤害已由 Turret1003 结算，喷雾只播放动画。
    protected override void DealBullet() { }

    private IEnumerator DespawnAfterLifetime()
    {
        yield return new WaitForSeconds(lifetime);
        Despawn();
    }
}
