using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameProgress
{
    InLobby,
    WaitBattleReady,
    BattleStart,
}

public enum BattleSessionRequestState
{
    UnInitialized,
    Invaild,
    WaitingClaiming,
    Claimed,
    Processed,
}

public struct BattleSessionRequest
{
    public string Key; //请求id
    public BattleSessionRequestState State; //当前请求状态
    public int LevelId;
}

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    public GameProgress Progress { get; private set; }
    public PlayerProgressService ProgressService { get; private set; }
    private PlayerSaveStore store;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = GameObject.Find("GameManager").GetComponent<GameManager>();
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        GameInit();
        DontDestroyOnLoad(this.gameObject);
    }

    private void GameInit()
    {
        GameConfig.Load();
        store = new PlayerSaveStore();
        ProgressService = new PlayerProgressService(store);
        InitEvents();
        Progress = GameProgress.InLobby;
    }

    public void InitEvents()
    {
        SceneManager.sceneLoaded += RestLoadingBattle;
        SceneManager.sceneLoaded += RestLoadingLobby;
    }

    #region 从战斗场景回到大厅

    private bool loadingLobby = false;

    public void RestLoadingLobby(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Lobby")
            loadingLobby = false;
    }

    public void ReturnLobby(SceneTeleport teleport)
    {
        if (teleport == null)
            throw new System.ArgumentNullException(nameof(teleport));

        if (Progress == GameProgress.InLobby || loadingLobby)
            return;

        loadingLobby = true;
        Progress = GameProgress.InLobby;
        RestBattleRequset();
        teleport.ReturnLobby();
    }

    private void RestBattleRequset()
    {
        battleRequest.State = BattleSessionRequestState.UnInitialized;
    }

    #endregion


    #region 进入战斗场景初始化业务

    private bool loadingBattle = false;

    private BattleSessionRequest battleRequest;

    public BattleSessionRequest BattleRequest => battleRequest;

    public void StartBattle(int levelId, SceneTeleport teleport)
    {
        if (teleport == null)
            throw new System.ArgumentNullException(nameof(teleport));

        if (
            loadingBattle
            || Progress != GameProgress.InLobby
            || battleRequest.State != BattleSessionRequestState.UnInitialized
            || loadingLobby
        )
            return;

        loadingBattle = true;

        Progress = GameProgress.WaitBattleReady;
        battleRequest = CreateBattleSessionRequest(levelId);
        teleport.GoBattle();
    }

    public void RestLoadingBattle(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Battle")
            loadingBattle = false;
    }

    private BattleSessionRequest CreateBattleSessionRequest(int levelId)
    {
        return new BattleSessionRequest
        {
            Key = Guid.NewGuid().ToString(),
            State = BattleSessionRequestState.WaitingClaiming,
            LevelId = levelId,
        };
    }

    public bool TryClaimBattleSessionRequest(out BattleSessionRequest request)
    {
        request = default;
        if (
            string.IsNullOrWhiteSpace(battleRequest.Key)
            || battleRequest.State != BattleSessionRequestState.WaitingClaiming
        )
            return false;

        battleRequest.State = BattleSessionRequestState.Claimed;
        request = BattleRequest;
        return true;
    }

    public bool OnBattleSessionRequestProcessed(BattleSessionRequest request)
    {
        if (request.State == BattleSessionRequestState.Claimed && request.Key != battleRequest.Key)
        {
            Debug.LogWarning($"请求已过时{request.Key}");
            return false;
        }
        battleRequest.State = BattleSessionRequestState.Processed;
        Progress = GameProgress.BattleStart;
        return true;
    }

    #endregion
}
