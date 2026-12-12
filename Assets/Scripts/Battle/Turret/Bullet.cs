using System;
using DG.Tweening;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    protected bool initialized;

    protected int targetSpawnVersion;
    protected IDamagable target;

    protected int damageVal;
    protected float speed;
    protected float range;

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
        int bulletLevel,
        float range
    )
    {
        if (initialized)
            return;

        PrimaryInit(
            targetSpawnVersion,
            target,
            damageVal,
            speed,
            startTransform,
            bulletLevel,
            range
        );
        SpecialInit();

        initialized = true;
    }

    protected virtual void SpecialInit() { }

    private void PrimaryInit(
        int targetSpawnVersion,
        IDamagable target,
        int damageVal,
        float speed,
        Transform startTransform,
        int bulletLevel,
        float range
    )
    {
        this.targetSpawnVersion = targetSpawnVersion;
        this.target = target;
        this.damageVal = damageVal;
        this.speed = speed;
        this.bulletLevel = bulletLevel;
        this.range = range;

        gameObject.transform.position = startTransform.position;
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

    protected virtual bool CheckDespawn()
    {
        return !initialized
            || target == null
            || !target.GetIsAlive()
            || targetSpawnVersion != target.GetSpawnVersion();
    }

    protected virtual void CheckAttack()
    {
        float distance = Vector2.Distance(
            gameObject.transform.position,
            target.GetTransform().position
        );
        if (Mathf.Abs(distance) < 0.1f)
            Attack();
    }

    protected virtual void Attack()
    {
        target.TakeDamage(damageVal);
        Despawn();
    }

    protected virtual void Fly()
    {
        Vector2 targetPos = target.GetTransform().position;
        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;

        transform.right = direction;

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.GetTransform().position,
            speed * Time.deltaTime
        );
    }

    protected virtual void Despawn()
    {
        initialized = false;
        target = null;
        AssetProvider.Instance.Pool.Release(gameObject);
    }
}
