using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerInputManager))]
public sealed class DragonKeyboardCruise : MonoBehaviour
{
    [SerializeField] private GameObject blueDragonPrefab;
    [SerializeField, Min(0f)] private float redSpeed = 5f;
    [SerializeField, Min(0f)] private float blueSpeed = 5f;

    private PlayerInputManager inputManager;
    private GameObject redDragonPrefab;
    private Keyboard sharedKeyboard;
    private Rigidbody2D redBody;
    private Rigidbody2D blueBody;
    private Vector2 redDirection;
    private Vector2 blueDirection;

    private void Awake()
    {
        inputManager = GetComponent<PlayerInputManager>();
        redDragonPrefab = inputManager.playerPrefab;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.enterKey.wasPressedThisFrame || !inputManager.joiningEnabled)
            return;

        sharedKeyboard = keyboard;
        if (PlayerInput.GetPlayerByIndex(0) == null)
        {
            redDirection = Vector2.right;
            redBody = JoinKeyboardDragon(0, redDragonPrefab, redDirection * redSpeed);
        }

        if (PlayerInput.GetPlayerByIndex(1) == null)
        {
            blueDirection = Vector2.left;
            blueBody = JoinKeyboardDragon(1, blueDragonPrefab, blueDirection * blueSpeed);
        }
    }

    private Rigidbody2D JoinKeyboardDragon(int index, GameObject prefab, Vector2 initialVelocity)
    {
        inputManager.playerPrefab = prefab;
        PlayerInput player = inputManager.JoinPlayer(playerIndex: index,
            controlScheme: "Keyboard&Mouse", pairWithDevice: sharedKeyboard);
        if (player == null)
            return null;

        // The original movement component still handles spawn initialization.
        //player.GetComponent<PlayerMovement>().enabled = false;
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        body.rotation = 0f;
        body.linearVelocity = initialVelocity;
        return body;
    }

    //private void FixedUpdate()
    //{
    //    // Read each key set directly so the two PlayerInput instances cannot mask one another.
    //    if (sharedKeyboard == null || !sharedKeyboard.added)
    //        return;

    //    ApplySteering(redBody, redSpeed, ref redDirection,
    //        sharedKeyboard.aKey, sharedKeyboard.dKey, sharedKeyboard.sKey, sharedKeyboard.wKey);
    //    ApplySteering(blueBody, blueSpeed, ref blueDirection,
    //        sharedKeyboard.leftArrowKey, sharedKeyboard.rightArrowKey,
    //        sharedKeyboard.downArrowKey, sharedKeyboard.upArrowKey);
    //}

    //private static void ApplySteering(Rigidbody2D body, float speed, ref Vector2 direction,
    //    KeyControl left, KeyControl right, KeyControl down, KeyControl up)
    //{
    //    if (body == null)
    //        return;

    //    Vector2 input = new Vector2(
    //        (right.isPressed ? 1 : 0) - (left.isPressed ? 1 : 0),
    //        (up.isPressed ? 1 : 0) - (down.isPressed ? 1 : 0));
    //    if (input.sqrMagnitude > 0f)
    //        direction = input.normalized;

    //    body.linearVelocity = direction * speed;
    //}

    //private void OnPlayerJoined(PlayerInput player)
    //{
    //    SelectNextPrefab();
    //}

    //private void OnPlayerLeft(PlayerInput player)
    //{
    //    if (player.playerIndex == 0)
    //        redBody = null;
    //    else if (player.playerIndex == 1)
    //        blueBody = null;

    //    SelectNextPrefab();
    //}

    //private void SelectNextPrefab()
    //{
    //    inputManager.playerPrefab = PlayerInput.GetPlayerByIndex(0) == null
    //        ? redDragonPrefab
    //        : blueDragonPrefab;
    //}
}
