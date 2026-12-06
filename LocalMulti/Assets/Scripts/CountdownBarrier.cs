using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class CountdownBarrier : MonoBehaviour
{
    [SerializeField] private RectTransform countdownArea;
    [SerializeField] private Camera arenaCamera;
    [SerializeField, Min(0f)] private float padding = 2f;

    private readonly Vector3[] corners = new Vector3[4];
    private BoxCollider2D barrier;

    private void Awake()
    {
        barrier = GetComponent<BoxCollider2D>();
    }

    private void Start()
    {
        Canvas.ForceUpdateCanvases();
        AlignWithCountdown();
    }

    private void LateUpdate()
    {
        AlignWithCountdown();
    }

    private void AlignWithCountdown()
    {
        countdownArea.GetWorldCorners(corners);
        float arenaDepth = transform.position.z;
        var arenaPlane = new Plane(Vector3.forward, new Vector3(0f, 0f, arenaDepth));
        Vector2 min = Vector2.positiveInfinity;
        Vector2 max = Vector2.negativeInfinity;
        foreach (Vector3 corner in corners)
        {
            // The timer is on a screen-space overlay. Project its corners onto the play plane.
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(null, corner);
            Ray ray = arenaCamera.ScreenPointToRay(screen);
            if (!arenaPlane.Raycast(ray, out float distance))
            {
                barrier.enabled = false;
                return;
            }

            Vector2 point = ray.GetPoint(distance);
            min = Vector2.Min(min, point);
            max = Vector2.Max(max, point);
        }

        Vector2 center = (min + max) * 0.5f;
        Vector3 position = new Vector3(center.x, center.y, arenaDepth);
        Vector2 size = max - min + Vector2.one * (padding * 2f);
        if (transform.position != position)
            transform.position = position;
        if (barrier.size != size)
            barrier.size = size;
        if (!barrier.enabled)
            barrier.enabled = true;
    }
}
