using System;
using System.Collections.Generic;
using UnityEngine;

public struct BattleEvent_SettleResult
{
    public bool IsVictory;
    public int MaxWave;
    public int WipeWave;
    public int LevelId;
    public IReadOnlyDictionary<int, int> Loots;
}

public class SettlePanel : View<SettleViewModel>, IViewTick
{
    private GameObject settlePanel;

    //事件列表
    private IDisposable setContentEvent;
    private IDisposable retryEvent;
    private IDisposable nextEvent;

    protected override void OnBound()
    {
        settlePanel = FindObject("BattleUI/Settle");
        RegisterPanel("SettlePanel", settlePanel);

        HandleEvent();
    }

    public void Tick(float datleTime)
    {
        Debug.Log(1);
    }

    private void HandleEvent()
    {
        setContentEvent = EventBus.Global.Subscribe<BattleEvent_SettleResult>(
            BattleEventNames.Settle,
            SetCurrentSettleContent
        );
        retryEvent = EventBus.Global.Subscribe(BattleEventNames.RetryCurrentLevelSuc, () =>
        {
            ClosePanel();
        });

        nextEvent = EventBus.Global.Subscribe(BattleEventNames.NextLevelSuc, () =>
        {
            ClosePanel();
        });
    }

    private void SetCurrentSettleContent(BattleEvent_SettleResult result)
    {
        OpenPanel("SettlePanel");
        SettleContentData model = ViewModel.GetModel<SettleContentData>();
        model.SettleResult.Value = result;
    }

    protected override void OnUnbound()
    {
        setContentEvent?.Dispose();
        setContentEvent = null;

        retryEvent?.Dispose();
        retryEvent = null;

        nextEvent?.Dispose();
        nextEvent = null;
    }
}
