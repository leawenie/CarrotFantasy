using UnityEngine;

public class SettleContentData
{
    public ObservableValue<BattleEvent_SettleResult> SettleResult { get; } =
        new ObservableValue<BattleEvent_SettleResult>(new BattleEvent_SettleResult());
}
