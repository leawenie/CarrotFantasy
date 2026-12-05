using System;
using UnityEngine;
using UnityEngine.UI;

public class GridBuild : MonoBehaviour
{
    private bool initialized;
    private cfg.LevelConfig levelConfig;

    public void Init(int levelId)
    {
        if (initialized)
            return;

        levelConfig = GameConfig.Tables.TbLevel.Get(levelId);
        if (levelConfig == null)
            throw new System.ArgumentNullException(nameof(levelConfig));

        initialized = true;
    }

    public void Rest()
    {
        initialized = false;
        levelConfig = null;
    }

    [SerializeField]
    private GameObject btnTmp;

    public void UpdateBuildBtn(Action<int> buildTurret)
    {
        if (!initialized)
            return;

        foreach (Transform transform in btnTmp.transform.parent)
        {
            transform.gameObject.SetActive(false);
        }
        foreach (int turretId in levelConfig.CanUseTurrets)
        {
            Transform buttonOwner = btnTmp.transform.parent.Find($"turret{turretId}");
            if (buttonOwner == null)
            {
                GameObject buttonInstance = GameObject.Instantiate(
                    btnTmp,
                    btnTmp.transform.parent,
                    false
                );
                buttonOwner = buttonInstance.transform;
                buttonOwner.gameObject.name = $"turret{turretId}";
            }

            Button button = buttonOwner.GetComponent<Button>();
            Image img = buttonOwner.GetComponent<Image>();

            int id = turretId;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => buildTurret?.Invoke(id));

            cfg.TurretConfig config = GameConfig.Tables.TbTurret.DataMap[turretId];
            AssetProvider.Instance.GetTurretBuildIcon(config.BuildButtonIcon[0], out Sprite sprite);
            img.sprite = sprite;
            buttonOwner.gameObject.SetActive(true);
        }
    }

    public void UpdateCanBuild()
    {
        if (!initialized)
            return;
        int playerGold = 1000;
        foreach (int turretId in levelConfig.CanUseTurrets)
        {
            cfg.TurretConfig config = GameConfig.Tables.TbTurret.Get(turretId);
            if (config == null)
                continue;
            Transform buttonOwner = btnTmp.transform.parent.Find($"turret{turretId}");
            if (buttonOwner == null)
                continue;

            Image img = buttonOwner.GetComponent<Image>();

            bool canBuild = playerGold >= config.UpgradeCost[0];
            AssetProvider.Instance.GetTurretBuildIcon(
                config.BuildButtonIcon[canBuild ? 0 : 1],
                out Sprite sprite
            );
            img.sprite = sprite;
        }
    }
}
