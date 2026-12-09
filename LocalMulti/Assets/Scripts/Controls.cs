using Unity.Tutorials.Editor;
using Unity.VisualScripting;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.InputSystem;

public class Controls : MonoBehaviour
{

    private PlayerInput playerInput;

    public ClassPicker gameManager;

    private PlayerMovement playerMovement;

    public bool asteroid;

    [SerializeField] private SpriteRenderer playerSprite;

    [SerializeField] private Sprite spaceShipSprite;

    [SerializeField] private Sprite asteroidSprite;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        playerInput.actions.FindActionMap("Player").Enable();
        gameManager = GameObject.FindGameObjectWithTag("Manager").GetComponent<ClassPicker>();
        playerMovement = GetComponent<PlayerMovement>();

        //gameManager.ClassPick();

        //asteroid = gameManager.Player1Entered;

        //gameManager.Player2CanEnter();

        //if (asteroid == true)
        //{
        //    //playerSprite.sprite = asteroidSprite;
        //    Debug.Log("Asteroid loaded");
        //}
        //else
        //{
        //    //playerSprite.sprite = spaceShipSprite;
        //    Debug.Log("Spaceship loaded");
        //}

        //playerMovement.CheckClass();


    }

    public Vector2 Move() => playerInput.actions["Move"].ReadValue<Vector2>();
    public bool JumpTrigger() => playerInput.actions["Jump"].triggered;
    public bool JumpHeld() => playerInput.actions["Jump"].ReadValue<float>() > 0.1f;
    public bool Shoot() => playerInput.actions["Shoot"].triggered;
}
