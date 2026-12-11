using System;
using DG.Tweening;
using UnityEngine;

public class Monster : MonoBehaviour, IDamagable
{
    public int MonsterId { get; private set; }
    public int Hp { get; private set; }
    public bool IsAlive => Hp > 0;
    public bool CanBeFocused { get; private set; } = true;

    private cfg.MonsterConfig Config;
    private System.Collections.Generic.List<int> roadPath = new();
    private int nextRoadIndex;
    private int currentRoadIndex;
    private Tween moveTween;
    private int spawnVersion;

    private bool initialized;

    private Action<GameObject> onDeadCallback;

    [SerializeField]
    private GameObject focusedMark;

    public void Init(
        int monsterId,
        System.Collections.Generic.List<int> roadPath,
        Action<GameObject> onDeadCallback
    )
    {
        if (initialized)
            return;

        Config = GameConfig.Tables.TbMonster.Get(monsterId);
        MonsterId = Config.MonsterId;
        Hp = Config.Hp;
        this.roadPath = roadPath;
        currentRoadIndex = 0;
        nextRoadIndex = 0;
        this.onDeadCallback = onDeadCallback;
        spawnVersion++;

        initialized = true;
    }

    void FixedUpdate()
    {
        if (!initialized || !IsAlive)
            return;
        Move();
        CheckAttack();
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
                new UnitKilledEventParam { UnitType = KilledUnitType.Monster, Id = MonsterId }
            );
            Despawn();
        }
    }

    public bool GetIsAlive()
    {
        return IsAlive;
    }

    private void Move()
    {
        if (!IsAlive)
            return;

        GridItem destinationGrid = GridManager.Instance.GetGridByIndex(roadPath[nextRoadIndex]);
        bool reached =
            Mathf.Abs(
                Vector2.Distance(
                    gameObject.transform.position,
                    destinationGrid.gameObject.transform.position
                )
            ) <= 0.1f;
        if (reached)
        {
            currentRoadIndex = nextRoadIndex;
            if (currentRoadIndex == roadPath.Count - 1)
                return;
            nextRoadIndex = Mathf.Clamp(++nextRoadIndex, 0, roadPath.Count - 1);

            GridItem nextGrid = GridManager.Instance.GetGridByIndex(roadPath[nextRoadIndex]);
            Vector2 nextPos = nextGrid.transform.position;
            float moveDistance = Vector2.Distance(gameObject.transform.position, nextPos);
            float moveTimeCost = moveDistance / Config.MoveSpeed;
            StopMove();
            moveTween = transform.DOMove(nextPos, moveTimeCost);
        }
    }

    private void CheckAttack()
    {
        if (!IsAlive || !initialized)
            return;
        bool canEatCarrot = currentRoadIndex == (roadPath.Count - 1);
        if (!canEatCarrot)
            return;

        if (Carrot.Instance.IsAlive)
        {
            Carrot.Instance.TakeDamage(Config.AttackVal);
            Despawn();
        }
    }

    private void StopMove()
    {
        moveTween?.Kill();
        moveTween = null;
    }

    void OnDisable()
    {
        StopMove();
    }

    private void Despawn()
    {
        StopMove();

        Action<GameObject> callback = onDeadCallback;
        onDeadCallback = null;
        callback?.Invoke(this.gameObject);
    }

    public void Rest()
    {
        initialized = false;
        Config = null;
        MonsterId = -1;
        Hp = -1;
        roadPath = null;
        currentRoadIndex = 0;
        nextRoadIndex = 0;
        onDeadCallback = null;
        focusedMark.SetActive(false);
    }
}
