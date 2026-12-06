using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradePanel : MonoBehaviour
{
    [SerializeField]
    private Button upgradeButton;

    [SerializeField]
    private Button demolishButton;

    [SerializeField]
    private TextMeshProUGUI upgradeCost_txt;

    [SerializeField]
    private TextMeshProUGUI demolishRtn_txt;

    [SerializeField]
    private Sprite[] upgradeButtonIcons;

    public void ShowUpgradePanel()
    {
        if (GridManager.Instance.InteractionFocusGrid == null)
        {
            Debug.LogWarning("当前未选择格子");
            return;
        }

        gameObject.transform.position = GridManager
            .Instance
            .InteractionFocusGrid
            .gameObject
            .transform
            .position;

        this.gameObject.SetActive(true);

        UpgradeButtonInfo();
    }

    public void HideUpgradePanel()
    {
        gameObject.SetActive(false);
    }

    private void UpgradeButtonInfo(int playerGold = 1000)
    {
        GridItem grid = GridManager.Instance.InteractionFocusGrid;
        if (grid == null)
            return;
        Turret turret = grid.Turret;
        if (turret == null)
            return;

        cfg.TurretConfig config = GameConfig.Tables.TbTurret.Get(turret.TurretId);
        int turretLevel = turret.TurretLevel;
        bool reachMaxLevel = turretLevel >= config.UpgradeCost.Count;
        Image img = upgradeButton.gameObject.GetComponent<Image>();

        if (reachMaxLevel)
        {
            img.sprite = upgradeButtonIcons[0];
            upgradeCost_txt.gameObject.SetActive(false);
        }
        else
        {
            int upgradeCost = config.UpgradeCost[turretLevel];
            img.sprite = upgradeButtonIcons[upgradeCost <= playerGold ? 1 : 2];

            upgradeCost_txt.text = upgradeCost.ToString();
            upgradeCost_txt.gameObject.SetActive(true);
        }

        demolishRtn_txt.text = config.DemolishCost[turretLevel - 1].ToString();
    }

    public void BindUpgradeAndDemolishFunc(Action upgrade, Action demolish)
    {
        upgradeButton.onClick.RemoveAllListeners();
        demolishButton.onClick.RemoveAllListeners();
        upgradeButton.onClick.AddListener(() =>
        {
            upgrade?.Invoke();
            UpgradeButtonInfo();
        });
        demolishButton.onClick.AddListener(() =>
        {
            demolish?.Invoke();
            UpgradeButtonInfo();
        });
    }
}
