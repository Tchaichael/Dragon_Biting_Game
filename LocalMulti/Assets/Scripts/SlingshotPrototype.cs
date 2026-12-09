//hello george
//i would describe this system as "fairly janky" but it works o_o

//im using a plane with a collider over the whole thing to get mouse up/down events
//so just put this script on that and it should be able to figure everything out

using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

public class SlingshotPrototype : MonoBehaviour
{
    [SerializeField] private int launchPower;

    [SerializeField] private Camera cam;

    //basically to incorporate this in the game just make the script that changes the body btwn players
    //also set this throwable variable to the player without the tail
    //should be pretty simple hopefully
    public Rigidbody2D throwable;
    [SerializeField] private LineRenderer pointHint;
    [SerializeField] private GameObject cursor;

    private bool mouseIsDown = false;

    private BoxCollider2D myCollider;



    void Start()
    {
        myCollider = GetComponent<BoxCollider2D>();
        pointHint.gameObject.SetActive(false);
    }

    void Update()
    {
        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        mousePos = ClampVector3(mousePos, new Vector3(-8,-4.5f,0), new Vector3(8,4.5f,0));

        cursor.transform.position = mousePos;

        if (mouseIsDown) {
            OnMouseDrag();
        }
    }

    void OnMouseDown() {
        mouseIsDown = true;
        pointHint.gameObject.SetActive(true);
    }

    void OnMouseDrag() {
        //Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        //mousePos.z = 0;

        //cursor.transform.position = mousePos;

        //mousePos = throwable.gameObject.transform.InverseTransformPoint(mousePos);
        //updates the guidline thing although this is the most janky part
        
        //Vector3 hintPos = mousePos - throwable.gameObject.transform.position;
       // hintPos.z = 20;

        Vector2 heading = cursor.transform.position-throwable.transform.position;
        
        
       //clamps length of hint line to be within a portion of the screen, numbers may need to be adjusted for the actual play arena 
        //hintPos = ClampVector3(hintPos, new Vector3(-8,-4.5f,0), new Vector3(8,4.5f,0));


        pointHint.SetPosition(0,Vector3.Lerp(new Vector3(throwable.gameObject.transform.position.x,throwable.gameObject.transform.position.y,0),cursor.transform.position,0.2f));


        //pointHint.SetPosition(0,throwable.gameObject.transform.position);
        pointHint.SetPosition(1,cursor.transform.position);

        //throwable.gameObject.transform.LookAt(cursor.transform.position,Vector3.right);

        //Vector2 direction = target.position - transform.position;
        var rotationVar = Quaternion.FromToRotation(Vector3.up, heading);
        rotationVar *= Quaternion.Euler(0, 0, -90);
        throwable.gameObject.transform.rotation = rotationVar;
    }

    void OnMouseUp() {
        mouseIsDown = false;

        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);

        
        //print(mousePos);
        //print(throwable.gameObject.transform.InverseTransformPoint(mousePos));

        //mousePos = throwable.gameObject.transform.InverseTransformPoint(mousePos)

        //gets a vector between the position of the throwable and the mouse position
        Vector2 heading = mousePos-throwable.transform.position;
        var distance = heading.magnitude;


        //adds force in the opposite of the heading vector (so away from mouse)
        throwable.AddForce(heading*distance*launchPower);

        pointHint.gameObject.SetActive(false);
    }

    Vector3 ClampVector3(Vector3 value, Vector3 min, Vector3 max)
    {
        return new Vector3(
            Mathf.Clamp(value.x, min.x, max.x),
            Mathf.Clamp(value.y, min.y, max.y),
            Mathf.Clamp(value.z, min.z, max.z)
        );
    }

}
