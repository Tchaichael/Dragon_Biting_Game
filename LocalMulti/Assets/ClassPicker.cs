using UnityEngine;

public class ClassPicker : MonoBehaviour
{
    public bool Player1Entered;

    [SerializeField] public int asteroidLeft;

    [SerializeField] public int shipLives;

    void Start()
    {
        Player1Entered = false;
    }

    public void ClassPick()
    {
        if(Player1Entered == false)
        {
            Debug.Log("Player 1 Entered");

        }
        else
        {
            Debug.Log("Player 2 Entered");
        }
    }

    public void Player2CanEnter()
    {
        Player1Entered = true;
    }
}
