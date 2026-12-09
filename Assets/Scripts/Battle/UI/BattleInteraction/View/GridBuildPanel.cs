using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridBuildPanel : View<BattleInteractionViewModel>
{
    private GameObject panel;
    private GameObject interactionAsset;

    private GameObject buildButtonTmp;

    private IDisposable interactionEvent;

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
            (BattleInteractionEvent info) => ShowGridBuildPanel(info)
        );
    }

    private void GetObjects()
    {
        interactionAsset = FindObject("InteractionAsset");
    }

    private void InitAssets()
    {
        panel = GameObject.Instantiate(
            AssetProvider.Instance.GridBuildPrefab,
            interactionAsset.transform,
            false
        );

        panel.SetActive(false);

        buildButtonTmp = FindObject("BtnRoot/btntmp", panel.transform);
    }

    public void ShowGridBuildPanel(BattleInteractionEvent info)
    {
        if (info.InteractionType == BattleInteractionType.GridBuild)
        {
            cfg.LevelConfig config = GameConfig.Tables.TbLevel.DataMap[info.LevelId];
            if (config == null)
                return;

            foreach (Transform button in buildButtonTmp.transform.parent)
            {
                button.gameObject.SetActive(false);
            }

            foreach (int turretId in config.CanUseTurrets)
            {
                cfg.TurretConfig turretConfig = GameConfig.Tables.TbTurret.Get(turretId);
                int cost = turretConfig.UpgradeCost[0];

                string iconName = GameConfig.Tables.TbTurret.DataMap[turretId].BuildButtonIcon[
                    info.PlayerGold >= cost ? 0 : 1
                ];

                AssetProvider.Instance.GetTurretBuildIcon(iconName, out Sprite sprite);

                GameObject buttonIns = buildButtonTmp
                    .transform.parent.Find($"Turret{turretId}")
                    ?.gameObject
                    ?? GameObject.Instantiate(
                        buildButtonTmp,
                        buildButtonTmp.transform.parent,
                        false
                    );

                buttonIns.name = $"Turret{turretId}";

                Image img = buttonIns.GetComponent<Image>();
                img.sprite = sprite;

                Button button = buttonIns.GetComponent<Button>();
                button.onClick.RemoveAllListeners();

                int id = turretId;
                int gridId = info.GridItem.GridIndex;
                button.onClick.AddListener(() => OnBuildButtonClick(gridId, id));

                buttonIns.SetActive(true);
            }
            panel.transform.position = info.GridItem.transform.position;
            panel.SetActive(true);
        }
        else
        {
            panel.SetActive(false);
        }
    }

    private void OnBuildButtonClick(int gridId, int turretId)
    {
        EventBus.Global.Publish(
            BattleEventNames.BuildTurret,
            new BuildRequsetArg { GridIndex = gridId, TurretId = turretId }
        );
    }
}
