using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerInputManager))]
public sealed class DragonKeyboardCruise : MonoBehaviour
{
    internal const float BlueSpriteHeading = 180f;

    [SerializeField] private GameObject blueDragonPrefab;
    [SerializeField, Min(0f)] private float redSpeed = 5f;
    [SerializeField, Min(0f)] private float blueSpeed = 5f;

    [Header("Spawn Settings")]
    public Vector2 redSpawnPosition = new Vector2(-9f, 0f);
    [Tooltip("World heading in degrees. 0 points right and 90 points up.")]
    public float redSpawnAngle;
    public Vector2 blueSpawnPosition = new Vector2(9f, 0f);
    [Tooltip("World heading in degrees. 180 points left.")]
    public float blueSpawnAngle = 180f;

    private PlayerInputManager inputManager;
    private DragonTailBite tailBite;
    private GameObject redDragonPrefab;
    private Keyboard sharedKeyboard;
    private Rigidbody2D redBody;
    private Rigidbody2D blueBody;

    private void Awake()
    {
        inputManager = GetComponent<PlayerInputManager>();
        tailBite = GetComponent<DragonTailBite>();
        redDragonPrefab = inputManager.playerPrefab;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (sharedKeyboard != null || keyboard == null || !inputManager.joiningEnabled)
            return;

        sharedKeyboard = keyboard;
        if (PlayerInput.GetPlayerByIndex(0) == null)
        {
            redBody = JoinKeyboardDragon(0, redDragonPrefab, redSpawnPosition, redSpawnAngle,
                DirectionFromAngle(redSpawnAngle) * redSpeed);
        }

        if (PlayerInput.GetPlayerByIndex(1) == null)
        {
            blueBody = JoinKeyboardDragon(1, blueDragonPrefab, blueSpawnPosition,
                blueSpawnAngle - BlueSpriteHeading, DirectionFromAngle(blueSpawnAngle) * blueSpeed);
        }

        Physics2D.SyncTransforms();
    }

    private Rigidbody2D JoinKeyboardDragon(int index, GameObject prefab, Vector2 position,
        float rotation, Vector2 initialVelocity)
    {
        inputManager.playerPrefab = prefab;
        PlayerInput player = inputManager.JoinPlayer(playerIndex: index,
            controlScheme: "Keyboard&Mouse", pairWithDevice: sharedKeyboard);
        if (player == null)
            return null;

        if (tailBite != null)
            tailBite.ConnectBiteSound(player);

        // Apply the scene spawn settings after the prefab's Awake methods run.
        player.GetComponent<PlayerMovement>().enabled = false;
        player.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, rotation));
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        body.linearVelocity = initialVelocity;
        return body;
    }

    private static Vector2 DirectionFromAngle(float angle)
    {
        float radians = angle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
    }

    private void FixedUpdate()
    {
        if (sharedKeyboard == null || !sharedKeyboard.added)
            return;

        ApplyCruise(redBody, redSpeed, 0f);
        ApplyCruise(blueBody, blueSpeed, BlueSpriteHeading);
    }

    private static void ApplyCruise(Rigidbody2D body, float speed, float spriteHeading)
    {
        if (body == null)
            return;

        body.linearVelocity = DirectionFromAngle(body.rotation + spriteHeading) * speed;
    }

    private void OnPlayerJoined(PlayerInput player)
    {
        SelectNextPrefab();
    }

    private void OnPlayerLeft(PlayerInput player)
    {
        if (player.playerIndex == 0)
            redBody = null;
        else if (player.playerIndex == 1)
            blueBody = null;

        SelectNextPrefab();
    }

    private void SelectNextPrefab()
    {
        inputManager.playerPrefab = PlayerInput.GetPlayerByIndex(0) == null
            ? redDragonPrefab
            : blueDragonPrefab;
    }
}
