using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    private SceneTeleport teleport;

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

        teleport = new SceneTeleport();
    }

    private void GameInit()
    {
        GameConfig.Load();
    }

    public void StartBattle(int levelId) { }
}
