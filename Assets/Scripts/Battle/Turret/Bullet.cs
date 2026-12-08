using DG.Tweening;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private bool initialized;

    private int targetSpawnVersion;
    private IDamagable target;

    private int damageVal;
    private float speed;

    public void Init(
        int targetSpawnVersion,
        IDamagable target,
        int damageVal,
        float speed,
        Transform startTransform
    )
    {
        if (initialized)
            return;

        this.targetSpawnVersion = targetSpawnVersion;
        this.target = target;
        this.damageVal = damageVal;
        this.speed = speed;
        gameObject.transform.position = startTransform.position;

        initialized = true;
    }

    void FixedUpdate()
    {
        if (!initialized)
            return;

        if (CheckDespawn())
        {
            Despawn();
            return;
        }
        Fly();
        CheckAttack();
    }

    private bool CheckDespawn()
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

    private void Attack()
    {
        target.TakeDamage(damageVal);
        Despawn();
    }

    private void Fly()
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

    private void Despawn()
    {
        initialized = false;
        target = null;
        AssetProvider.Instance.Pool.Release(gameObject);
    }
}
