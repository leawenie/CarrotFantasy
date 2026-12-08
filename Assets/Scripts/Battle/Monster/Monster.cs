using System;
using DG.Tweening;
using UnityEngine;

public class Monster : MonoBehaviour
{
    public int MonsterId { get; private set; }
    public int Hp { get; private set; }
    public bool IsAlive => Hp > 0;

    private cfg.MonsterConfig Config;
    private System.Collections.Generic.List<int> roadPath = new();
    private int nextRoadIndex;
    private int currentRoadIndex;
    private Tween moveTween;

    private bool initialized;

    public void Init(int monsterId, System.Collections.Generic.List<int> roadPath)
    {
        if (initialized)
            return;

        Config = GameConfig.Tables.TbMonster.Get(monsterId);
        MonsterId = Config.MonsterId;
        Hp = Config.Hp;
        this.roadPath = roadPath;
        currentRoadIndex = 0;
        nextRoadIndex = 0;

        initialized = true;
    }

    void FixedUpdate()
    {
        if (!initialized || !IsAlive)
            return;
        Move();
        CheckAttack();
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
            Rest();
            AssetProvider.Instance.Pool.Release(gameObject);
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

    public void Rest()
    {
        initialized = false;
        Config = null;
        MonsterId = -1;
        Hp = -1;
        roadPath = null;
        currentRoadIndex = 0;
        nextRoadIndex = 0;
    }
}
