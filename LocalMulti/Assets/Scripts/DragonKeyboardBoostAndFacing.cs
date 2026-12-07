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
        public int Turn;
    }

    private void Awake()
    {
        cruise = GetComponent<DragonKeyboardCruise>();
    }

    private void Update()
    {
        if (!cruise.isActiveAndEnabled)
            return;

        ReadSteering(0, 0f, ref red);
        ReadSteering(1, DragonKeyboardCruise.BlueSpriteHeading, ref blue);
    }

    private void ReadSteering(int playerIndex, float spriteHeading, ref SteeringState state)
    {
        PlayerInput player = PlayerInput.GetPlayerByIndex(playerIndex);
        Keyboard keyboard = player != null ? player.GetDevice<Keyboard>() : null;
        if (keyboard == null || !keyboard.added || !player.TryGetComponent(out Rigidbody2D body))
        {
            state = default;
            return;
        }

        if (state.Body != body)
        {
            state.Body = body;
            state.Heading = body.rotation + spriteHeading;
        }
        state.Keyboard = keyboard;

        state.Turn = playerIndex == 0
            ? Held(keyboard.sKey) - Held(keyboard.wKey)
            : Held(keyboard.downArrowKey) - Held(keyboard.upArrowKey);
    }

    private static int Held(KeyControl key)
    {
        return key.isPressed ? 1 : 0;
    }

    private void FixedUpdate()
    {
        if (!cruise.isActiveAndEnabled)
            return;

        ApplySteering(ref red, 0f, red.Keyboard?.leftShiftKey.isPressed == true);
        ApplySteering(ref blue, DragonKeyboardCruise.BlueSpriteHeading, blue.Keyboard?.nKey.isPressed == true);
    }

    private void ApplySteering(ref SteeringState state, float spriteHeading, bool boost)
    {
        Rigidbody2D body = state.Body;
        if (body == null || !state.Keyboard.added)
            return;

        // Cruise supplies the base speed. Steering changes the heading only while a key is held.
        float speed = body.linearVelocity.magnitude;
        state.Heading += state.Turn * turnSpeed * Time.fixedDeltaTime;
        body.rotation = state.Heading - spriteHeading;
        body.angularVelocity = 0f;

        if (boost)
            speed *= boostMultiplier;

        float radians = state.Heading * Mathf.Deg2Rad;
        body.linearVelocity = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * speed;
    }
}
