using UnityEngine;

public class BattleManager : MonoBehaviour
{
    private BitMillBootstrap uiBootstrap; //UI启动模块
    private BattleSession session;

    [SerializeField]
    private BattleInteraction interaction;

    private void Awake()
    {
        GameConfig.Load(); //待删除

        //获取引用
        uiBootstrap = GetComponent<BitMillBootstrap>();

        session = new BattleSession();

        // bool suc = GameManager.Instance.TryClaimBattleSessionRequest(
        //     out BattleSessionRequest request
        // );
        // if (!suc)
        // {
        //     BattleController.Instance.ReturnLobby();
        //     return;
        // }
        // bool pass = GameManager.Instance.OnBattleSessionRequestProcessed(request);
        // if (!pass)
        // {
        //     BattleController.Instance.ReturnLobby();
        //     return;
        // }

        int levelId = 1001;
        cfg.LevelConfig levelConfig = GameConfig.Tables.TbLevel.Get(levelId);
        if (levelConfig == null)
            throw new System.InvalidOperationException($"不存在Id为{levelId}的关卡配置");

        session.StartBattle(levelId); //拉起战斗会话
        interaction.Init(levelId); //启动交互系统
        uiBootstrap.BootstrapBitMillUI(); //启动局内UI
    }

    void Update()
    {
        session?.Tick(Time.deltaTime);
    }

    void OnDestroy() { }
}
