using UnityEngine;

public class Bullet1004 : Bullet
{
    private Vector2 startPos;
    private Vector2 finalPos;
    private bool isGoing;
    private bool finish;
    public int FlightVersion { get; private set; }

    protected override void SpecialInit()
    {
        startPos = transform.position;

        Vector2 targetPos = target.GetTransform().position;
        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;
        finalPos = startPos + direction * range;

        transform.right = direction;
        isGoing = true;
        finish = false;
    }

    protected override void Fly()
    {
        if (isGoing && !finish)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                finalPos,
                speed * Time.fixedDeltaTime
            );
            if (Vector2.Distance(transform.position, finalPos) <= 0.001f)
                isGoing = false;
        }
        else if (!isGoing && !finish)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                startPos,
                speed * Time.fixedDeltaTime
            );
            if (Vector2.Distance(transform.position, startPos) <= 0.001f)
                finish = true;
        }
    }

    protected override void CheckAttack() { }

    protected override bool CheckDespawn()
    {
        return !initialized
            || target == null
            || targetSpawnVersion != target.GetSpawnVersion()
            || finish;
    }

    protected override void Despawn()
    {
        finish = false;
        base.Despawn();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null)
            return;
        IDamagable damagable = collision.GetComponent<IDamagable>();
        if (damagable == null)
            return;

        damagable.TakeDamage(damageVal);
    }
}
