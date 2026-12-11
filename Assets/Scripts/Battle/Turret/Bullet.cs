using System;
using DG.Tweening;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private bool initialized;

    private int targetSpawnVersion;
    private IDamagable target;

    private int damageVal;
    private float speed;

    private static readonly int LevelInt = Animator.StringToHash("level");

    [SerializeField]
    private Animator animator;
    private int bulletLevel;

    public void Init(
        int targetSpawnVersion,
        IDamagable target,
        int damageVal,
        float speed,
        Transform startTransform,
        int bulletLevel
    )
    {
        if (initialized)
            return;

        this.targetSpawnVersion = targetSpawnVersion;
        this.target = target;
        this.damageVal = damageVal;
        this.speed = speed;
        this.bulletLevel = bulletLevel;

        gameObject.transform.position = startTransform.position;

        initialized = true;
    }

    protected virtual void OnEnable()
    {
        if (initialized && animator != null)
            animator.SetInteger(LevelInt, bulletLevel);
    }

    void FixedUpdate()
    {
        if (!initialized)
            return;
        DealBullet();
    }

    protected virtual void DealBullet()
    {
        if (CheckDespawn())
        {
            Despawn();
            return;
        }
        Fly();
        CheckAttack();
    }

    protected bool CheckDespawn()
    {
        return !initialized
            || target == null
            || !target.GetIsAlive()
            || targetSpawnVersion != target.GetSpawnVersion();
    }

    private void CheckAttack()
    {
        float distance = Vector2.Distance(
            gameObject.transform.position,
            target.GetTransform().position
        );
        if (Mathf.Abs(distance) < 0.1f)
            Attack();
    }

    protected void Attack()
    {
        target.TakeDamage(damageVal);
        Despawn();
    }

    protected void Fly()
    {
        // transform.LookAt(target.GetTransform());
        Vector2 targetPos = target.GetTransform().position;
        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;

        transform.right = direction;

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.GetTransform().position,
            speed * Time.deltaTime
        );
    }

    protected void Despawn()
    {
        initialized = false;
        target = null;
        AssetProvider.Instance.Pool.Release(gameObject);
    }
}
