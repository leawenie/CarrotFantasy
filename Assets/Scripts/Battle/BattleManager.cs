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
        GameConfig.Load();
        int levelId = 1001;
        // bool suc = GameManager.Instance.TryClaimBattleSessionRequest(
        //     out BattleSessionRequest request
        // );
        // if (!suc)
        // {
        //     BattleController.Instance.ReturnLobby();
        //     this.gameObject.SetActive(false);
        //     return;
        // }
        // bool pass = GameManager.Instance.OnBattleSessionRequestProcessed(request);
        // if (!pass)
        // {
        //     BattleController.Instance.ReturnLobby();
        //     this.gameObject.SetActive(false);
        //     return;
        // }

        //获取引用
        uiBootstrap = GetComponent<BitMillBootstrap>();
        session = new BattleSession();

        // LevelId = request.LevelId;
        LevelId = levelId;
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

    private void HandleEvents()
    {
        ui_settle_goHome = EventBus.Global.Subscribe(BattleEventNames.GoHome, ReturnLobby);
    }

    void Update()
    {
        session?.Tick(Time.deltaTime);
        interaction.SetCanInteraction(session.State == SessionState.Running);
    }

    private void CleanupSession()
    {
        interaction?.SetCanInteraction(false);
        session?.EndBattle();
    }

    private void ReturnLobby()
    {
        if (GameManager.Instance.Progress != GameProgress.BattleStart)
            return;
        CleanupSession();
        BattleController.Instance.ReturnLobby();
    }

    void OnDestroy()
    {
        ui_settle_goHome?.Dispose();
        ui_settle_goHome = null;
    }
}
