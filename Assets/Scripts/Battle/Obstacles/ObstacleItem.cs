using UnityEngine;

public class ObstacleItem : MonoBehaviour
{
    private bool initialized;

    public int ObstacleId { get; private set; }

    private cfg.ObstacleConfig config;

    [SerializeField]
    private GameObject icon;

    public void Init(int obstacleId)
    {
        if (initialized)
            return;

        ObstacleId = obstacleId;
        config = GameConfig.Tables.TbObstacle.Get(ObstacleId);
        if (config == null)
            throw new System.InvalidOperationException($"不存在Id为{ObstacleId}的障碍物");

        Render();
        initialized = true;
    }

    private void Render()
    {
        string iconName = config.ObstacleIcon;
        if (!AssetProvider.Instance.GetObstalceIcon(iconName, out Sprite sprite))
            Debug.LogWarning($"Id为{ObstacleId}的障碍物无名为{iconName}的图标素材");
        icon.GetComponent<SpriteRenderer>().sprite = sprite ?? null;
    }

    void OnDestroy()
    {
        Rest();
    }

    public void Rest()
    {
        initialized = false;
    }
}
