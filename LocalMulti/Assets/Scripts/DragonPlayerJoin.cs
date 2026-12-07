using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerInputManager))]
public sealed class DragonPlayerJoin : MonoBehaviour
{
    [SerializeField] private GameObject blueDragonPrefab;
    [SerializeField, Min(0f)] private float keyboardMoveSpeed = 5f;

    private PlayerInputManager inputManager;
    private GameObject originalDragonPrefab;
    private (Rigidbody2D Body, InputAction Move) redKeyboardDragon;
    private (Rigidbody2D Body, InputAction Move) blueKeyboardDragon;

    private void Awake()
    {
        inputManager = GetComponent<PlayerInputManager>();
        originalDragonPrefab = inputManager.playerPrefab;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.enterKey.wasPressedThisFrame ||
            !inputManager.joiningEnabled || inputManager.playerCount >= 2)
            return;

        if (PlayerInput.GetPlayerByIndex(0) == null)
            redKeyboardDragon = JoinKeyboardDragon(0, originalDragonPrefab, keyboard);

        if (PlayerInput.GetPlayerByIndex(1) == null)
            blueKeyboardDragon = JoinKeyboardDragon(1, blueDragonPrefab, keyboard);
    }

    private (Rigidbody2D Body, InputAction Move) JoinKeyboardDragon(
        int playerIndex, GameObject prefab, Keyboard keyboard)
    {
        inputManager.playerPrefab = prefab;
        PlayerInput player = inputManager.JoinPlayer(playerIndex: playerIndex,
            controlScheme: "Keyboard&Mouse", pairWithDevice: keyboard);
        if (player == null)
            return default;

        // JoinPlayer returns after the new player's Awake methods have run.
        player.GetComponent<PlayerMovement>().enabled = false;
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        body.rotation = 0f;
        InputAction move = player.actions.FindAction("Player/Move", throwIfNotFound: true);
        SetKeyboardBindings(move, playerIndex == 1);
        move.Enable();
        return (body, move);
    }

    private void FixedUpdate()
    {
        MoveKeyboardDragon(redKeyboardDragon);
        MoveKeyboardDragon(blueKeyboardDragon);
    }

    private void MoveKeyboardDragon((Rigidbody2D Body, InputAction Move) dragon)
    {
        if (dragon.Body == null)
            return;

        Vector2 direction = Vector2.ClampMagnitude(dragon.Move.ReadValue<Vector2>(), 1f);
        if (direction.sqrMagnitude > 0f)
            dragon.Body.MovePosition(dragon.Body.position + direction * (keyboardMoveSpeed * Time.fixedDeltaTime));
    }

    private void OnPlayerJoined(PlayerInput player)
    {
        SelectNextPrefab();
    }

    private void OnPlayerLeft(PlayerInput player)
    {
        if (player.playerIndex == 0)
            redKeyboardDragon = default;
        else if (player.playerIndex == 1)
            blueKeyboardDragon = default;

        SelectNextPrefab();
    }

    private void SelectNextPrefab()
    {
        inputManager.playerPrefab = PlayerInput.GetPlayerByIndex(0) == null
            ? originalDragonPrefab
            : blueDragonPrefab;
    }

    private static void SetKeyboardBindings(InputAction move, bool isBlueDragon)
    {
        for (int i = 0; i < move.bindings.Count; i++)
        {
            string path = move.bindings[i].path;
            bool isWasd = path == "<Keyboard>/w" || path == "<Keyboard>/a" ||
                          path == "<Keyboard>/s" || path == "<Keyboard>/d";
            bool isArrow = path == "<Keyboard>/upArrow" || path == "<Keyboard>/leftArrow" ||
                           path == "<Keyboard>/downArrow" || path == "<Keyboard>/rightArrow";
            if (isBlueDragon ? isWasd : isArrow)
                move.ApplyBindingOverride(i, string.Empty);
        }
    }
}
