using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurretUpgradePanel : View<BattleInteractionViewModel>
{
    private GameObject panel;
    private GameObject interactionAsset;

    private IDisposable interactionEvent;

    private TextMeshProUGUI upgradeCost_Txt;
    private TextMeshProUGUI demolishCost_Txt;
    private Button upgradeButton;
    private Button demolishButton;

    protected override void OnBound()
    {
        GetObjects();
        InitAssets();

        HandleEvents();
    }

    protected override void OnUnbound()
    {
        interactionEvent.Dispose();
    }

    private void HandleEvents()
    {
        interactionEvent = EventBus.Global.Subscribe(
            BattleEventNames.InteractionBuild,
            (BattleInteractionEvent info) => ShowUpgradePanel(info)
        );
    }

    private void GetObjects()
    {
        interactionAsset = FindObject("InteractionAsset");
    }

    private void InitAssets()
    {
        panel = GameObject.Instantiate(
            AssetProvider.Instance.UpgradePanelPrefab,
            interactionAsset.transform,
            false
        );

        upgradeCost_Txt = FindObject<TextMeshProUGUI>("Upgrade/GoldCount_Txt", panel.transform);
        demolishCost_Txt = FindObject<TextMeshProUGUI>("Demolish/GoldCount_Txt", panel.transform);

        upgradeButton = FindObject<Button>("Upgrade", panel.transform);
        demolishButton = FindObject<Button>("Demolish", panel.transform);

        panel.SetActive(false);
    }

    public void ShowUpgradePanel(BattleInteractionEvent info)
    {
        if (info.InteractionType == BattleInteractionType.GridUpgrade)
        {
            GridData data = info.GridItem.GetGridData();
            cfg.TurretConfig config = GameConfig.Tables.TbTurret.Get(data.TurretId);
            if (config == null)
                return;

            bool reachMaxLevel = data.TurretLevel >= config.UpgradeCost.Count;
            upgradeCost_Txt.gameObject.SetActive(!reachMaxLevel);
            bool canUpgrade =
                !reachMaxLevel && info.PlayerGold >= config.UpgradeCost[data.TurretLevel];

            if (reachMaxLevel)
            {
                upgradeButton.gameObject.GetComponent<Image>().sprite = AssetProvider
                    .Instance
                    .UpgradeButtonIcon[2];
            }
            else
            {
                upgradeButton.gameObject.GetComponent<Image>().sprite = AssetProvider
                    .Instance
                    .UpgradeButtonIcon[canUpgrade ? 1 : 0];
                upgradeCost_Txt.text = config.UpgradeCost[data.TurretLevel].ToString();
            }

            demolishCost_Txt.text = config.DemolishCost[data.TurretLevel - 1].ToString();

            upgradeButton.onClick.RemoveAllListeners();
            demolishButton.onClick.RemoveAllListeners();

            if (canUpgrade)
            {
                upgradeButton.onClick.AddListener(() =>
                    EventBus.Global.Publish(BattleEventNames.UpgradeTurret, info.GridItem.GridIndex)
                );
            }
            demolishButton.onClick.AddListener(() =>
                EventBus.Global.Publish(BattleEventNames.DemolishTurret, info.GridItem.GridIndex)
            );

            panel.transform.position = info.GridItem.transform.position;
            panel.SetActive(true);
        }
        else
        {
            panel.SetActive(false);
        }
    }
}
