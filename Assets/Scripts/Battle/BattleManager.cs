using System;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    private BitMillBootstrap uiBootstrap; //UI启动模块
    private BattleSession session;

    [SerializeField]
    private BattleInteraction interaction;

    public int LevelId { get; private set; }

    private void Awake()
    {
        bool suc = GameManager.Instance.TryClaimBattleSessionRequest(
            out BattleSessionRequest request
        );
        if (!suc)
        {
            BattleController.Instance.ReturnLobby();
            this.gameObject.SetActive(false);
            return;
        }
        bool pass = GameManager.Instance.OnBattleSessionRequestProcessed(request);
        if (!pass)
        {
            BattleController.Instance.ReturnLobby();
            this.gameObject.SetActive(false);
            return;
        }

        //获取引用
        uiBootstrap = GetComponent<BitMillBootstrap>();
        session = new BattleSession();

        LevelId = request.LevelId;

        cfg.LevelConfig levelConfig = GameConfig.Tables.TbLevel.Get(LevelId);
        if (levelConfig == null)
            throw new System.InvalidOperationException($"不存在Id为{LevelId}的关卡配置");

        session.StartBattle(LevelId); //拉起战斗会话
        interaction.Init(LevelId, session); //启动交互系统
        interaction.SetCanInteraction(true);

        HandleEvents(); //订阅事件
    }

    void Start()
    {
        uiBootstrap.BootstrapBitMillUI(); //启动局内UI
    }

    private IDisposable ui_settle_nextLevel;
    private IDisposable ui_settle_goHome;
    private IDisposable ui_settle_retry;

    private void HandleEvents()
    {
        ui_settle_goHome = EventBus.Global.Subscribe(BattleEventNames.GoHome, ReturnLobby);
        ui_settle_retry = EventBus.Global.Subscribe(
            BattleEventNames.RetryCurrentLevel,
            RetryCurretnLevel
        );
        ui_settle_nextLevel = EventBus.Global.Subscribe(BattleEventNames.NextLevel, NextLevel);
    }

    void Update()
    {
        session?.Tick(Time.deltaTime);
        interaction.SetCanInteraction(session.State == SessionState.Running);
    }

    private void CleanupSession()
    {
        interaction?.ResetForNewBattle();
        session?.EndBattle();
    }

    private void ReturnLobby()
    {
        if (GameManager.Instance.Progress != GameProgress.BattleStart)
            return;
        CleanupSession();
        BattleController.Instance.ReturnLobby();
    }

    private bool acceptRetryRequest;

    private void RetryCurretnLevel()
    {
        if (session.State != SessionState.Defeated || acceptRetryRequest)
            return;
        acceptRetryRequest = true;
        CleanupSession();
        session.StartBattle(LevelId); //拉起战斗会话
        interaction.SetCanInteraction(true); //启用战斗交互
        if (session.State == SessionState.Running)
        {
            acceptRetryRequest = false;
            EventBus.Global.Publish(BattleEventNames.RetryCurrentLevelSuc);
        }
    }

    private bool acceptNextRequest;

    private void NextLevel()
    {
        if (session.State != SessionState.Victory || acceptNextRequest)
            return;
        acceptNextRequest = true;
        CleanupSession();
        int nextLevel = GameConfig.Tables.TbLevel.Get(LevelId).NextLevel;
        session.StartBattle(nextLevel); //拉起战斗会话
        interaction.SetLevelId(nextLevel);
        interaction.SetCanInteraction(true); //启用战斗交互
        if (session.State == SessionState.Running)
        {
            LevelId = nextLevel;
            acceptNextRequest = false;
            EventBus.Global.Publish(BattleEventNames.NextLevelSuc);
        }
    }

    void OnDestroy()
    {
        ui_settle_goHome?.Dispose();
        ui_settle_goHome = null;

        ui_settle_retry?.Dispose();
        ui_settle_retry = null;

        ui_settle_nextLevel?.Dispose();
        ui_settle_nextLevel = null;
    }
}
