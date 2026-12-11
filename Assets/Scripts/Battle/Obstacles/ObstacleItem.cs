using System;
using UnityEngine;

public class ObstacleItem : MonoBehaviour, IDamagable
{
    private bool initialized;

    public int ObstacleId { get; private set; }

    private cfg.ObstacleConfig config;

    [SerializeField]
    private GameObject icon;

    [SerializeField]
    private BoxCollider2D selectionCollider;

    [SerializeField]
    private GameObject focusedMark;

    public int Hp { get; private set; }
    public bool CanBeFocused { get; private set; } = true;
    private int spawnVersion;
    public bool IsAlive => Hp > 0;
    private Action onDeadCallback;

    public void Init(int obstacleId, Action onDeadCallback)
    {
        if (initialized)
            return;

        ObstacleId = obstacleId;
        config = GameConfig.Tables.TbObstacle.Get(ObstacleId);
        if (config == null)
            throw new System.InvalidOperationException($"不存在Id为{ObstacleId}的障碍物");
        spawnVersion++;
        Hp = config.Hp;
        this.onDeadCallback = onDeadCallback;

        Render();
        initialized = true;
    }

    public void OnFocused()
    {
        focusedMark.SetActive(true);
    }

    public void OnLostFocus()
    {
        focusedMark.SetActive(false);
    }

    public Transform GetTransform()
    {
        return gameObject.transform;
    }

    public int GetSpawnVersion()
    {
        return spawnVersion;
    }

    public void TakeDamage(int damageVal)
    {
        if (!initialized || !IsAlive)
            return;

        Hp -= damageVal;
        if (Hp <= 0)
        {
            EventBus.Global.Publish(
                BattleEventNames.UnitKilled,
                new UnitKilledEventParam { UnitType = KilledUnitType.Obstacle, Id = ObstacleId }
            );
            Despawn();
        }
    }

    public void Despawn()
    {
        Action callback = onDeadCallback;
        onDeadCallback = null;
        callback?.Invoke();

        Rest();
        AssetProvider.Instance.Pool.Release(gameObject);
    }

    public bool GetIsAlive()
    {
        return IsAlive;
    }

    private void Render()
    {
        string iconName = config.ObstacleIcon;
        if (!AssetProvider.Instance.GetObstalceIcon(iconName, out Sprite sprite))
            Debug.LogWarning($"Id为{ObstacleId}的障碍物无名为{iconName}的图标素材");
        icon.GetComponent<SpriteRenderer>().sprite = sprite ?? null;

        if (sprite == null)
            return;

        Bounds bounds = sprite.bounds;
        selectionCollider.size = (Vector2)bounds.size;
        selectionCollider.offset = (Vector2)bounds.center;

        focusedMark.transform.position = new Vector2(
            transform.position.x,
            transform.position.y + bounds.size.y * 0.7f
        );
    }

    void OnDestroy()
    {
        Rest();
    }

    public void Rest()
    {
        initialized = false;
        if (focusedMark != null)
            focusedMark.SetActive(false);
    }
}
