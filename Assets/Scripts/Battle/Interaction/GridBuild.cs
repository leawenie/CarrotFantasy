using System;
using UnityEngine;
using UnityEngine.UI;

public class GridBuild : MonoBehaviour
{
    [SerializeField]
    private GameObject btnTmp;

    public void UpdateBuildBtn(
        System.Collections.Generic.IReadOnlyList<int> canUseTurrets,
        Action<int> buildTurret
    )
    {
        foreach (Transform transform in btnTmp.transform.parent)
        {
            transform.gameObject.SetActive(false);
        }

        foreach (int turretId in canUseTurrets)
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

    public void UpdateCanBuild(
        System.Collections.Generic.IReadOnlyDictionary<int, bool> canBuildMap
    )
    {
        foreach (int turretId in canBuildMap.Keys)
        {
            Transform buttonOwner = btnTmp.transform.parent.Find($"turret{turretId}");
            if (buttonOwner == null)
                continue;
            Image img = buttonOwner.GetComponent<Image>();

            cfg.TurretConfig config = GameConfig.Tables.TbTurret.DataMap[turretId];
            bool canBuild = canBuildMap[turretId];
            Debug.Log(config.BuildButtonIcon[canBuild ? 0 : 1]);
            AssetProvider.Instance.GetTurretBuildIcon(
                config.BuildButtonIcon[canBuild ? 0 : 1],
                out Sprite sprite
            );
            img.sprite = sprite;
        }
    }
}
