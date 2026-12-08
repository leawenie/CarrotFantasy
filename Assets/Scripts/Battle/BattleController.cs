using UnityEngine;

public class BattleController : MonoBehaviour
{
    private static BattleController _instance;
    public static BattleController Instance
    {
        get
        {
            if (_instance == null)
                _instance = GameObject.Find("BattleController").GetComponent<BattleController>();
            return _instance;
        }
    }

    void Awake()
    {
        _instance = this;
    }

    [SerializeField]
    private SceneTeleport teleport;

    public void ReturnLobby()
    {
        Time.timeScale = 1f;
        GameManager.Instance.ReturnLobby(teleport);
    }
}
