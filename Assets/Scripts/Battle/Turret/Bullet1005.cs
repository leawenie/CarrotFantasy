using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet1005 : Bullet
{
    [SerializeField]
    private LineRenderer lineRenderer;

    [SerializeField, Min(0.01f)]
    private float displayDuration = 0.18f;

    protected override void DealBullet() { }

    public void SetTargets(Vector3 muzzle, IReadOnlyList<Vector3> targets)
    {
        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = targets.Count + 1;
        lineRenderer.SetPosition(0, muzzle);

        for (int i = 0; i < targets.Count; i++)
            lineRenderer.SetPosition(i + 1, targets[i]);

        StartCoroutine(ReturnAfterDisplay());
    }

    private IEnumerator ReturnAfterDisplay()
    {
        yield return new WaitForSeconds(displayDuration);
        lineRenderer.positionCount = 0;
        Despawn();
    }
}
