using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
[DefaultExecutionOrder(100)]
public sealed class DragonMovementBounds : MonoBehaviour
{
    [Tooltip("Bottom-left movement limit in camera viewport coordinates, where (0, 0) is the bottom-left corner.")]
    public Vector2 viewportMin = Vector2.zero;

    [Tooltip("Top-right movement limit in camera viewport coordinates, where (1, 1) is the top-right corner.")]
    public Vector2 viewportMax = Vector2.one;

    private Rigidbody2D[] dragonBodies;
    private Vector2[] bodyPositions;
    private SpriteRenderer[] dragonSprites;

    private void Awake()
    {
        dragonBodies = GetComponentsInChildren<Rigidbody2D>(true);
        bodyPositions = new Vector2[dragonBodies.Length];
        dragonSprites = GetComponentsInChildren<SpriteRenderer>(true);
    }

    private void LateUpdate()
    {
        Camera sceneCamera = Camera.main;
        if (sceneCamera == null)
            return;

        Vector2 min = Vector2.Min(viewportMin, viewportMax);
        Vector2 max = Vector2.Max(viewportMin, viewportMax);
        var movementPlane = new Plane(Vector3.forward, transform.position);
        Ray lowerRay = sceneCamera.ViewportPointToRay(
            new Vector3(Mathf.Clamp01(min.x), Mathf.Clamp01(min.y)));
        Ray upperRay = sceneCamera.ViewportPointToRay(
            new Vector3(Mathf.Clamp01(max.x), Mathf.Clamp01(max.y)));
        if (!movementPlane.Raycast(lowerRay, out float lowerDistance) ||
            !movementPlane.Raycast(upperRay, out float upperDistance))
            return;

        Vector2 lower = lowerRay.GetPoint(lowerDistance);
        Vector2 upper = upperRay.GetPoint(upperDistance);

        Vector2 position = transform.position;
        Vector2 visibleMin = position;
        Vector2 visibleMax = position;
        foreach (SpriteRenderer sprite in dragonSprites)
        {
            if (sprite == null || !sprite.enabled || !sprite.gameObject.activeInHierarchy || sprite.sprite == null)
                continue;

            Bounds bounds = sprite.bounds;
            visibleMin = Vector2.Min(visibleMin, bounds.min);
            visibleMax = Vector2.Max(visibleMax, bounds.max);
        }

        Vector2 correction = new Vector2(
            KeepInside(visibleMin.x, visibleMax.x, lower.x, upper.x),
            KeepInside(visibleMin.y, visibleMax.y, lower.y, upper.y));
        if (correction == Vector2.zero)
            return;

        TranslateDragon(correction);
    }

    private void TranslateDragon(Vector2 correction)
    {
        // Capture positions before moving the root, which also moves child transforms.
        for (int i = 0; i < dragonBodies.Length; i++)
            bodyPositions[i] = dragonBodies[i].position;

        for (int i = 0; i < dragonBodies.Length; i++)
        {
            Rigidbody2D body = dragonBodies[i];
            body.position = bodyPositions[i] + correction;

            if (!body.simulated || body.bodyType == RigidbodyType2D.Static)
                continue;

            Vector2 velocity = body.linearVelocity;
            if (velocity.x * correction.x < 0f)
                velocity.x = 0f;
            if (velocity.y * correction.y < 0f)
                velocity.y = 0f;
            body.linearVelocity = velocity;
        }
    }

    private static float KeepInside(float spriteMin, float spriteMax, float limitMin, float limitMax)
    {
        float minShift = limitMin - spriteMin;
        float maxShift = limitMax - spriteMax;
        if (minShift > maxShift)
            return (minShift + maxShift) * 0.5f;

        return Mathf.Clamp(0f, minShift, maxShift);
    }
}
