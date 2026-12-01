using UnityEngine;

public class testview : View<TestPanelViewModel>
{
    protected override void OnBound()
    {
        Debug.Log("111");
    }
}
