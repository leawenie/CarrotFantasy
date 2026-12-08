using System;
using NUnit.Framework.Interfaces;
using UnityEngine;

public struct BattleEvent_SettleResult
{
    public bool IsVictory;
    public int MaxWave;
    public int WipeWave;
    public int LevelId;
}

public class SettlePanel : View<SettleViewModel>
{
    private GameObject settlePanel;

    //事件列表
    private IDisposable setContentEvent;

    protected override void OnBound()
    {
        settlePanel = FindObject("BattleUI/Settle");
        RegisterPanel("SettlePanel", settlePanel);

        HandleEvent();
    }

    private void HandleEvent()
    {
        setContentEvent = EventBus.Global.Subscribe<BattleEvent_SettleResult>(
            BattleEventNames.Settle,
            SetCurrentSettleContent
        );
    }

    private void SetCurrentSettleContent(BattleEvent_SettleResult result)
    {
        OpenPanel("SettlePanel");
        SettleContentData model = ViewModel.GetModel<SettleContentData>();
        model.SettleResult.Value = result;
    }

    protected override void OnUnbound()
    {
        setContentEvent.Dispose();
    }
}
