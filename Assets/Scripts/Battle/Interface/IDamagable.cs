using UnityEngine;

public interface IDamagable
{
    public void TakeDamage(int damageVal);
    public bool GetIsAlive();
    public int GetSpawnVersion();
    public Transform GetTransform();
}
