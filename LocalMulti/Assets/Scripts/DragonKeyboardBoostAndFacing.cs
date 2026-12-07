using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

[DisallowMultipleComponent]
[RequireComponent(typeof(DragonKeyboardCruise))]
[DefaultExecutionOrder(100)]
public sealed class DragonKeyboardBoostAndFacing : MonoBehaviour
{
    [SerializeField, Min(1f)] private float boostMultiplier = 2f;
    [SerializeField, Min(1f)] private float turnSpeed = 180f;

    private DragonKeyboardCruise cruise;
    private SteeringState red;
    private SteeringState blue;

    private struct SteeringState
    {
        public Rigidbody2D Body;
        public Keyboard Keyboard;
        public float Heading;
        public Vector2 Steering;
    }

    //private void Awake()
    //{
    //    cruise = GetComponent<DragonKeyboardCruise>();
    //}

    //private void Update()
    //{
    //    if (!cruise.isActiveAndEnabled)
    //        return;

    //    ReadSteering(0, 0f, ref red);
    //    ReadSteering(1, 180f, ref blue);
    //}

    //private void ReadSteering(int playerIndex, float spriteHeading, ref SteeringState state)
    //{
    //    PlayerInput player = PlayerInput.GetPlayerByIndex(playerIndex);
    //    Keyboard keyboard = player != null ? player.GetDevice<Keyboard>() : null;
    //    if (keyboard == null || !keyboard.added || !player.TryGetComponent(out Rigidbody2D body))
    //    {
    //        state = default;
    //        return;
    //    }

    //    if (state.Body != body)
    //    {
    //        state.Body = body;
    //        state.Heading = body.rotation + spriteHeading;
    //    }
    //    state.Keyboard = keyboard;

    //    state.Steering = playerIndex == 0
    //        ? new Vector2(Held(keyboard.dKey) - Held(keyboard.aKey),
    //            Held(keyboard.wKey) - Held(keyboard.sKey))
    //        : new Vector2(Held(keyboard.rightArrowKey) - Held(keyboard.leftArrowKey),
    //            Held(keyboard.upArrowKey) - Held(keyboard.downArrowKey));
    //}

    //private static int Held(KeyControl key)
    //{
    //    return key.isPressed ? 1 : 0;
    //}

    //private void FixedUpdate()
    //{
    //    if (!cruise.isActiveAndEnabled)
    //        return;

    //    ApplySteering(ref red, 0f, red.Keyboard?.leftShiftKey.isPressed == true);
    //    ApplySteering(ref blue, 180f, blue.Keyboard?.nKey.isPressed == true);
    //}

    //private void ApplySteering(ref SteeringState state, float spriteHeading, bool boost)
    //{
    //    Rigidbody2D body = state.Body;
    //    if (body == null || !state.Keyboard.added)
    //        return;

    //    // Cruise supplies the base speed. Steering changes the heading only while a key is held.
    //    float speed = body.linearVelocity.magnitude;
    //    if (state.Steering != Vector2.zero)
    //    {
    //        float targetHeading = Mathf.Atan2(state.Steering.y, state.Steering.x) * Mathf.Rad2Deg;
    //        state.Heading = Mathf.MoveTowardsAngle(state.Heading, targetHeading,
    //            turnSpeed * Time.fixedDeltaTime);
    //    }
    //    body.rotation = state.Heading - spriteHeading;
    //    body.angularVelocity = 0f;

    //    if (boost)
    //        speed *= boostMultiplier;

    //    float radians = state.Heading * Mathf.Deg2Rad;
    //    body.linearVelocity = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * speed;
    //}
}
