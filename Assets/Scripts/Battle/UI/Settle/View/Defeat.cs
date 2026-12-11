using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Defeat : View<SettleViewModel>
{
    private GameObject content;

    private TextMeshProUGUI maxWaveTxt;
    private TextMeshProUGUI waveDecadeTxt;
    private TextMeshProUGUI waveUnitTxt;
    private TextMeshProUGUI levelInfoTxt;

    private Button retryButton;
    private Button homeButton;

    protected override void OnBound()
    {
        GetObjects();

        HandleConnection();
        HandleButtons();
    }

    protected override void OnUnbound()
    {
        retryButton.onClick.RemoveAllListeners();
        homeButton.onClick.RemoveAllListeners();
    }

    private void GetObjects()
    {
        content = FindObject("BattleUI/Settle/Defeat");

        maxWaveTxt = FindObject<TextMeshProUGUI>("BattleUI/Settle/Defeat/info/waveMaxTxt");
        waveDecadeTxt = FindObject<TextMeshProUGUI>("BattleUI/Settle/Defeat/info/waveDecade");
        waveUnitTxt = FindObject<TextMeshProUGUI>("BattleUI/Settle/Defeat/info/waveUnit");
        levelInfoTxt = FindObject<TextMeshProUGUI>("BattleUI/Settle/Defeat/info/levelInfo");

        retryButton = FindObject<Button>("BattleUI/Settle/Defeat/Btns/retry");
        homeButton = FindObject<Button>("BattleUI/Settle/Defeat/Btns/home");
    }

    private void HandleButtons()
    {
        retryButton.onClick.AddListener(RetryRequest);
        homeButton.onClick.AddListener(ReturnLobby);
    }

    private void ReturnLobby()
    {
        EventBus.Global.Publish(BattleEventNames.GoHome);
    }

    private void RetryRequest()
    {
        EventBus.Global.Publish(BattleEventNames.RetryCurrentLevel);
    }

    private void HandleConnection()
    {
        Connect((SettleContentData model) => model.SettleResult, ShowDefeat);
    }

    public void ShowDefeat(BattleEvent_SettleResult result, BattleEvent_SettleResult dirty)
    {
        content.SetActive(!result.IsVictory);
        if (result.IsVictory)
            return;

        maxWaveTxt.text = $"{result.MaxWave} 波怪物!";
        waveDecadeTxt.text = $"{result.WipeWave / 10}";
        waveUnitTxt.text = $"{result.WipeWave % 10}";
        levelInfoTxt.text = $"关卡: {result.LevelId}  当前处于普通模式";
    }
}
