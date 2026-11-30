using UnityEngine;

public class LevelContentData
{
    public ObservableValue<int> selectedMapId { get; } = new ObservableValue<int>(0);
}
