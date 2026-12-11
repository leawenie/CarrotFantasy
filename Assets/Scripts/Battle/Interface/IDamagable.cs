using UnityEngine;

public interface IDamagable
{
    public void TakeDamage(int damageVal);
    public bool GetIsAlive();
    public int GetSpawnVersion();
    public Transform GetTransform();
    public bool CanBeFocused { get; }
    public void OnFocused();
    public void OnLostFocus();
}
