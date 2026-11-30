using System.Collections.Generic;
using UnityEngine;

public sealed class DragonManager : MonoBehaviour
{
    [Min(0), Tooltip("Number of visible body segments, excluding the head.")]
    public int bodyCount = 4;

    [Min(0f), Tooltip("Gap between body sprites, measured edge to edge in world units.")]
    public float bodySpacing = 0.008f;

    [Tooltip("Edge-to-edge gap to the first body sprite in world units. Negative values allow overlap with the head.")]
    public float headSpacing = 0.008f;

    [Min(0.01f), Tooltip("Uniform size multiplier for all body sprites. The head is unaffected.")]
    public float bodyScale = 1f;

    [SerializeField] private DragonBodySegment bodyPrefab;

    private readonly List<DragonBodySegment> segments = new List<DragonBodySegment>();
    private readonly List<Vector2> trail = new List<Vector2>();
    private Vector2 oldestTailDirection = Vector2.right;
    private void UpdateSegmentCount()
    {
        segments.RemoveAll(segment => segment == null);
        int requestedCount = Mathf.Max(0, bodyCount);
        while (segments.Count < requestedCount && bodyPrefab != null)
        {
            DragonBodySegment segment = Instantiate(bodyPrefab, transform);
            segment.name = $"Dragon Body {segments.Count + 1:00}";
            segments.Add(segment);
        }

        while (segments.Count > requestedCount)
        {
            int lastIndex = segments.Count - 1;
            DragonBodySegment segment = segments[lastIndex];
            segments.RemoveAt(lastIndex);
            segment.gameObject.SetActive(false);
            Destroy(segment.gameObject);
        }
    }

    public void TakeBodyFrom(DragonManager source)
    {
        if (source == null || source == this)
            return;

        source.UpdateSegmentCount();
        UpdateSegmentCount();
        foreach (DragonBodySegment segment in source.segments)
        {
            segment.transform.SetParent(transform, true);
            segment.name = $"Dragon Body {segments.Count + 1:00}";
            segments.Add(segment);
        }

        source.segments.Clear();
        source.bodyCount = 0;
        bodyCount = segments.Count;
    }

    public void UpdateBody(SpriteRenderer spriteRenderer, Vector2 tailDirection, float headScale, Rect windowBounds)
    {
        UpdateSegmentCount();

        Vector2 head = spriteRenderer.transform.position;
        float headDepth = spriteRenderer.transform.position.z;
        float bodyGap = Mathf.Max(0f, bodySpacing);
        Vector3 segmentScale = Vector3.one * Mathf.Max(0.01f, bodyScale);
        float distance = spriteRenderer.sprite != null
            ? spriteRenderer.sprite.bounds.extents.x * headScale
            : 0f;
        for (int i = 0; i < segments.Count; i++)
        {
            DragonBodySegment segment = segments[i];
            if (segment == null)
                continue;

            segment.transform.localScale = segmentScale;
            Vector3 segmentPosition = segment.transform.position;
            segmentPosition.z = headDepth;
            segment.transform.position = segmentPosition;
            float gap = i == 0 ? headSpacing : bodyGap;
            distance = Mathf.Max(0f, distance + segment.HalfLength + gap);
            Vector2 center = SampleTrail(head, distance);
            Vector2 before = SampleTrail(head, Mathf.Max(0f, distance - 0.12f));
            Vector2 after = SampleTrail(head, distance + 0.12f);
            Vector2 tangent = (after - before).normalized;
            if (tangent == Vector2.zero)
                tangent = tailDirection;

            Vector2 roundedCenter = center * 0.5f + (before + after) * 0.25f;
            segment.Place(roundedCenter, tangent);
            if (segment.SpriteRenderer != null && segment.SpriteRenderer.sprite != null)
            {
                segment.SpriteRenderer.sharedMaterial = spriteRenderer.sharedMaterial;
                segment.SpriteRenderer.color = spriteRenderer.color;
                segment.SpriteRenderer.sortingOrder = Mathf.Max(1, spriteRenderer.sortingOrder - i - 1);
                Vector2 constrained = FitInsideWindow(segment, roundedCenter, windowBounds);
                segment.Place(constrained, tangent);
                PushApart(segment, spriteRenderer, i == 0 ? headSpacing : bodyGap, windowBounds, tangent);
                for (int j = 0; j < i; j++)
                {
                    DragonBodySegment neighbor = segments[j];
                    if (neighbor != null)
                        PushApart(segment, neighbor.SpriteRenderer, bodyGap, windowBounds, tangent);
                }
            }

            distance += segment.HalfLength;
        }

        if (trail.Count == 0 || (head - trail[trail.Count - 1]).sqrMagnitude >= 0.000625f)
            trail.Add(head);

        float retainedDistance = distance + 0.6f;
        for (int i = trail.Count - 1; i > 0; i--)
        {
            Vector2 edge = trail[i - 1] - trail[i];
            retainedDistance -= edge.magnitude;
            if (retainedDistance <= 0f)
            {
                oldestTailDirection = edge.normalized;
                trail.RemoveRange(0, i - 1);
                break;
            }
        }
    }

    private static Vector2 FitInsideWindow(DragonBodySegment segment, Vector2 position, Rect window)
    {
        if (window.width <= 0f || window.height <= 0f)
            return position;

        Bounds sprite = segment.SpriteRenderer.bounds;
        Vector2 centerOffset = (Vector2)(sprite.center - segment.transform.position);
        Vector2 center = position + centerOffset;
        Vector2 extents = sprite.extents;
        float minX = Mathf.Min(window.xMin + extents.x, window.center.x);
        float maxX = Mathf.Max(window.xMax - extents.x, window.center.x);
        float minY = Mathf.Min(window.yMin + extents.y, window.center.y);
        float maxY = Mathf.Max(window.yMax - extents.y, window.center.y);
        return new Vector2(Mathf.Clamp(center.x, minX, maxX), Mathf.Clamp(center.y, minY, maxY)) - centerOffset;
    }

    private static void PushApart(DragonBodySegment segment, SpriteRenderer neighbor, float gap, Rect window, Vector2 tangent)
    {
        if (neighbor == null || neighbor.sprite == null)
            return;

        Bounds sprite = segment.SpriteRenderer.bounds;
        Bounds other = neighbor.bounds;
        Vector2 separation = sprite.center - other.center;
        float overlapX = sprite.extents.x + other.extents.x + gap - Mathf.Abs(separation.x);
        float overlapY = sprite.extents.y + other.extents.y + gap - Mathf.Abs(separation.y);
        if (overlapX <= 0f || overlapY <= 0f)
            return;

        Vector2 position = segment.transform.position;
        float signX = Mathf.Sign(separation.x == 0f ? tangent.x : separation.x);
        float signY = Mathf.Sign(separation.y == 0f ? tangent.y : separation.y);
        Vector2 horizontal = FitInsideWindow(segment, position + Vector2.right * signX * overlapX, window);
        Vector2 vertical = FitInsideWindow(segment, position + Vector2.up * signY * overlapY, window);
        bool canSeparateHorizontally = Mathf.Abs(horizontal.x - position.x) >= overlapX - 0.0001f;
        bool canSeparateVertically = Mathf.Abs(vertical.y - position.y) >= overlapY - 0.0001f;

        if (canSeparateHorizontally && (!canSeparateVertically || overlapX <= overlapY))
            segment.Place(horizontal, tangent);
        else if (canSeparateVertically)
            segment.Place(vertical, tangent);
    }

    private Vector2 SampleTrail(Vector2 head, float distance)
    {
        Vector2 point = head;
        for (int i = trail.Count - 1; i >= 0; i--)
        {
            Vector2 edge = trail[i] - point;
            float length = edge.magnitude;
            if (length > 0f && distance <= length)
                return point + edge * (distance / length);

            distance -= length;
            point = trail[i];
        }

        return point + oldestTailDirection * distance;
    }
}
