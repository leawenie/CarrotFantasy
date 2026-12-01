using UnityEngine;

public class BattleManager : MonoBehaviour
{
    private BitMillBootstrap uiBootstrap; //UI启动模块
    private BattleSession session;

    private void Awake()
    {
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

        session.StartBattle(1);
        uiBootstrap.BootstrapBitMillUI();
    }
}
