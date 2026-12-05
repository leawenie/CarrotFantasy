using UnityEngine;

/// <summary>
/// 用于提供大厅场景中可被销毁物体的引用，保证场景切换后还可以获取新创建的对象，以及转发这类对象的方法
/// </summary>
public sealed class LobbyController : MonoBehaviour
{
    private static LobbyController _instance;
    public static LobbyController Instance
    {
        get
        {
            if (_instance == null)
                _instance = GameObject.Find("LobbyController").GetComponent<LobbyController>();
            return _instance;
        }
    }

    void Awake()
    {
        _instance = this;
    }

    [SerializeField]
    private SceneTeleport teleport;

    public void StartBattle(int levelId)
    {
        GameManager.Instance.StartBattle(levelId, teleport);
    }
}
