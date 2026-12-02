using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class DragonPlane : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField, Min(1f)] private float framesPerSecond = 8f;
    [SerializeField, Min(0f)] private float moveSpeed = 4f;
    [SerializeField, Min(1f)] private float turnSpeed = 720f;
    [SerializeField, Min(1f)] private float steeringSpeed = 210f;
    [SerializeField, Min(1f)] private float boostMultiplier = 2f;
    [SerializeField, Min(0.05f)] private float spinDuration = 0.4f;
    [SerializeField, Min(0.05f)] private float facingTransitionDuration = 0.25f;
    [SerializeField] private DragonManager dragonManager;
    [SerializeField] private Camera movementCamera;
    [SerializeField] private bool useArrowKeys;
    [SerializeField] private DragonPlane stealBodyFrom;

    [Tooltip("Movement area in normalized viewport coordinates at 16:9. X and Y are the lower-left corner.")]
    public Rect windowViewport = new Rect(0.16f, 0.13f, 0.68f, 0.73f);

    private SpriteRenderer spriteRenderer;
    private float elapsedTime;
    private Quaternion targetRotation;
    private Vector2 lastDirection;
    private Vector2 tailDirection = Vector2.right;
    private Quaternion spinStartRotation;
    private float spinTimeRemaining;
    private bool spunDuringBoost;
    private Vector3 originalScale;
    private float facingBlend = 1f;
    private float targetFacingBlend = 1f;
    private float heading = 180f;
    private float edgeRecoveryTime;
    private Rect windowBounds;
    private bool touchingOtherHead;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
        if (movementCamera == null)
            movementCamera = Camera.main;
        targetRotation = Quaternion.AngleAxis(transform.eulerAngles.z, Vector3.forward);
        transform.rotation = targetRotation;
    }

    private void Update()
    {
        if (frames != null && frames.Length > 0)
        {
            elapsedTime = Mathf.Repeat(elapsedTime + Time.deltaTime, frames.Length / framesPerSecond);
            spriteRenderer.sprite = frames[Mathf.FloorToInt(elapsedTime * framesPerSecond) % frames.Length];
        }

        UpdateMovementAndRotation();
    }

    private void UpdateMovementAndRotation()
    {
        Keyboard keyboard = Keyboard.current;
        Vector2 steering = ReadSteering(keyboard);

        bool boosting = keyboard != null
            && (useArrowKeys ? keyboard.rightShiftKey.isPressed : keyboard.leftShiftKey.isPressed);
        if (!boosting)
            spunDuringBoost = false;

        edgeRecoveryTime = Mathf.Max(0f, edgeRecoveryTime - Time.deltaTime);
        if (steering != Vector2.zero && edgeRecoveryTime == 0f)
        {
            float desiredHeading = Mathf.Atan2(steering.y, steering.x) * Mathf.Rad2Deg;
            heading = Mathf.MoveTowardsAngle(heading, desiredHeading, steeringSpeed * Time.deltaTime);
            if (boosting && !spunDuringBoost && spinTimeRemaining <= 0f
                && lastDirection != Vector2.zero && steering != lastDirection)
            {
                spinStartRotation = transform.rotation;
                spinTimeRemaining = spinDuration;
                spunDuringBoost = true;
            }
        }

        // Keep the previous direction between key presses during the same boost.
        if (steering != Vector2.zero || !boosting)
            lastDirection = steering;

        float radians = heading * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        float speed = boosting ? moveSpeed * boostMultiplier : moveSpeed;
        MoveWithinWindow(direction, speed * Time.deltaTime);
        tailDirection = -direction;
        targetRotation = Quaternion.AngleAxis(heading - 180f, Vector3.forward);
        float horizontal = Mathf.Cos(heading * Mathf.Deg2Rad);
        if (Mathf.Abs(horizontal) > 0.08f)
            targetFacingBlend = horizontal > 0f ? -1f : 1f;

        if (spinTimeRemaining > 0f)
        {
            spinTimeRemaining = Mathf.Max(0f, spinTimeRemaining - Time.deltaTime);
            float progress = 1f - spinTimeRemaining / spinDuration;
            transform.rotation = Quaternion.AngleAxis(720f * progress, Vector3.forward)
                * spinStartRotation;
            return;
        }

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

        // Collapse and reopen the sprite along its local height as its facing changes.
        facingBlend = Mathf.MoveTowards(
            facingBlend, targetFacingBlend, 2f * Time.deltaTime / facingTransitionDuration);
        float easedBlend = Mathf.SmoothStep(-1f, 1f, (facingBlend + 1f) * 0.5f);
        transform.localScale = new Vector3(originalScale.x, originalScale.y * easedBlend, originalScale.z);
    }

    private Vector2 ReadSteering(Keyboard keyboard)
    {
        if (keyboard == null)
            return Vector2.zero;

        if (useArrowKeys)
        {
            return new Vector2(
                (keyboard.rightArrowKey.isPressed ? 1 : 0) - (keyboard.leftArrowKey.isPressed ? 1 : 0),
                (keyboard.upArrowKey.isPressed ? 1 : 0) - (keyboard.downArrowKey.isPressed ? 1 : 0));
        }

        return new Vector2(
            (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
            (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
    }

    private void MoveWithinWindow(Vector2 direction, float distance)
    {
        Vector3 position = transform.position;
        Vector2 next = (Vector2)position + direction * distance;
        if (movementCamera != null)
        {
            float depth = movementCamera.WorldToViewportPoint(position).z;
            float aspectScale = (16f / 9f) / movementCamera.aspect;
            float left = 0.5f + (windowViewport.xMin - 0.5f) * aspectScale;
            float right = 0.5f + (windowViewport.xMax - 0.5f) * aspectScale;
            Vector2 min = movementCamera.ViewportToWorldPoint(new Vector3(left, windowViewport.yMin, depth));
            Vector2 max = movementCamera.ViewportToWorldPoint(new Vector3(right, windowViewport.yMax, depth));
            windowBounds = Rect.MinMaxRect(min.x, min.y, max.x, max.y);

            float radius = 0f;
            if (spriteRenderer.sprite != null)
            {
                Bounds sprite = spriteRenderer.sprite.bounds;
                Vector2 farthestCorner = (Vector2)sprite.extents
                    + new Vector2(Mathf.Abs(sprite.center.x), Mathf.Abs(sprite.center.y));
                radius = Vector2.Scale(farthestCorner, originalScale).magnitude;
            }
            min = Vector2.Min(min + Vector2.one * radius, windowBounds.center);
            max = Vector2.Max(max - Vector2.one * radius, windowBounds.center);

            Vector2 inward = new Vector2(
                next.x < min.x ? 1f : next.x > max.x ? -1f : 0f,
                next.y < min.y ? 1f : next.y > max.y ? -1f : 0f);
            next = new Vector2(Mathf.Clamp(next.x, min.x, max.x), Mathf.Clamp(next.y, min.y, max.y));
            if (inward != Vector2.zero)
            {
                float spread = inward.x != 0f && inward.y != 0f ? 40f : 75f;
                heading = Mathf.Atan2(inward.y, inward.x) * Mathf.Rad2Deg + Random.Range(-spread, spread);
                edgeRecoveryTime = 0.35f;
            }
        }

        transform.position = new Vector3(next.x, next.y, position.z);
    }

    private void LateUpdate()
    {
        if (dragonManager != null)
        {
            ResolveBodyContact();
            dragonManager.UpdateBody(spriteRenderer, tailDirection, Mathf.Abs(originalScale.x), windowBounds);
        }
    }

    private void ResolveBodyContact()
    {
        if (stealBodyFrom == null || !stealBodyFrom.isActiveAndEnabled
            || spriteRenderer.sprite == null || stealBodyFrom.spriteRenderer.sprite == null)
        {
            touchingOtherHead = false;
            return;
        }

        Bounds own = spriteRenderer.bounds;
        Bounds other = stealBodyFrom.spriteRenderer.bounds;
        // Require clearance before another contact can transfer the body.
        if (touchingOtherHead)
            own.Expand(0.08f);

        bool touching = own.min.x <= other.max.x && own.max.x >= other.min.x
            && own.min.y <= other.max.y && own.max.y >= other.min.y;
        if (touching && !touchingOtherHead)
        {
            DragonManager otherManager = stealBodyFrom.dragonManager;
            if (otherManager != null)
            {
                if (otherManager.bodyCount > 0)
                    dragonManager.TakeBodyFrom(otherManager);
                else if (dragonManager.bodyCount > 0)
                    otherManager.TakeBodyFrom(dragonManager);
            }
        }

        touchingOtherHead = touching;
    }
}
