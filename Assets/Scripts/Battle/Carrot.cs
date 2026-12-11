using UnityEngine;

public class Carrot : MonoBehaviour, IDamagable
{
    private static Carrot _instance;
    public static Carrot Instance => _instance;

    public int Hp { get; private set; }
    public bool IsAlive => Hp > 0;
    public bool CanBeFocused { get; private set; } = false;

    private bool initialized;

    public void Init(int hp)
    {
        if (initialized)
            return;

        _instance = this;
        Hp = hp;

        initialized = true;
    }

    public void OnFocused() { }

    public void OnLostFocus() { }

    public void Rest()
    {
        _instance = null;
        initialized = false;
    }

    public void TakeDamage(int damageVal)
    {
        Hp -= damageVal;
    }

    public bool GetIsAlive()
    {
        return IsAlive;
    }

    public int GetSpawnVersion()
    {
        return 0;
    }

    public Transform GetTransform()
    {
        return gameObject.transform;
    }
}
