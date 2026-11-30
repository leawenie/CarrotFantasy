using System;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(UnityEngine.UI.ScrollRect))]
public class ScrollDragHandle : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [SerializeField]
    private float[] pagePositions;

    [SerializeField, Min(1f)]
    private float swipeThreshold = 60f;

    [SerializeField, Min(0.5f)]
    private float snapTime = 0.15f;

    private UnityEngine.UI.ScrollRect scrollRect;
    public int CurrentPage { get; private set; }
    private bool isSnapping;
    private float snapVelocity;

    //事件
    public event Action<int, int> OnPageChanged;

    void Awake()
    {
        scrollRect = GetComponent<UnityEngine.UI.ScrollRect>();
    }

    public void SetPagePosition(int childCount)
    {
        float spacing = 1f / (childCount - 1);
        pagePositions = new float[childCount];
        for (int i = 0; i < childCount; i++)
        {
            pagePositions[i] = i * spacing;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isSnapping = false;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        float dragX = eventData.position.x - eventData.pressPosition.x;
        int targetPage = CurrentPage;
        if (dragX <= -swipeThreshold)
            targetPage++;
        else if (dragX >= swipeThreshold)
            targetPage--;
        GoToPage(targetPage);
    }

    public void GoToPage(int pageIndex)
    {
        if (pagePositions == null || pagePositions.Length == 0)
            return;
        int previousPage = CurrentPage;
        CurrentPage = Mathf.Clamp(pageIndex, 0, pagePositions.Length - 1);
        scrollRect.StopMovement();
        snapVelocity = 0f;
        isSnapping = true;
        OnPageChanged?.Invoke(CurrentPage, previousPage);
    }

    public void NextPage() => GoToPage(CurrentPage + 1);

    public void PreviousPage() => GoToPage(CurrentPage - 1);

    private void LateUpdate()
    {
        if (!isSnapping)
            return;

        float target = pagePositions[CurrentPage];
        float next = Mathf.SmoothDamp(
            scrollRect.horizontalNormalizedPosition,
            target,
            ref snapVelocity,
            snapTime,
            Mathf.Infinity,
            Time.unscaledDeltaTime
        );

        if (Mathf.Abs(next - target) < 0.001f)
        {
            scrollRect.horizontalNormalizedPosition = target;
            isSnapping = false;
            return;
        }

        scrollRect.horizontalNormalizedPosition = next;
    }

    public void RestScrollRectHorizontalNormalizedPosition()
    {
        if (scrollRect != null)
        {
            scrollRect.horizontalNormalizedPosition = 0;
            int previousPage = CurrentPage;
            CurrentPage = 0;
            OnPageChanged?.Invoke(CurrentPage, previousPage);
        }
    }
}
