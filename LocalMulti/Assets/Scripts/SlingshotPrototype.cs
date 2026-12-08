using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

public class SlingshotPrototype : MonoBehaviour
{
    [SerializeField] private int launchPower;

    [SerializeField] private Camera cam;
    [SerializeField] private Rigidbody2D throwable;
    [SerializeField] private LineRenderer pointHint;

    private bool mouseIsDown = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pointHint.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (mouseIsDown) {
            OnMouseDrag();
        }
    }

    void OnMouseDown() {
        print("down");
        mouseIsDown = true;
        pointHint.gameObject.SetActive(true);
    }

    void OnMouseDrag() {
        print(Input.mousePosition);
        //pointHint.transform.Rotate(0,0,(Vector2.Angle(pointHint.transform.position,Input.mousePosition)* Mathf.Deg2Rad));


        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);

        pointHint.SetPosition(1,new Vector3(-mousePos.x,-mousePos.y,0));
		
		// rotate Y (green axis) towards mouse
		
		// rotate Y (green axis) away from mouse
		//transform.rotation = Quaternion.LookRotation(Vector3.forward, transform.position-mousePos);

		// rotate X (red axis) towards mouse
		//Vector3 perpendicular = Vector3.Cross(pointHint.transform.position-mousePos,Vector3.forward);
		//pointHint.transform.rotation = Quaternion.LookRotation(Vector3.forward, perpendicular);
    }

    void OnMouseUp() {
        print("released");
        mouseIsDown = false;

        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);

        Vector2 heading = mousePos-throwable.transform.position;
        var distance = heading.magnitude;
        Vector2 direction = heading/distance;

        print(direction);

        throwable.AddForce(-heading*launchPower);

        pointHint.gameObject.SetActive(false);
        //float radians = Vector2.Angle(mousePos,pointHint.transform.position);
        //throwable.AddForce(new Vector2((float)Mathf.Cos(radians), (float)Mathf.Sin(radians)));
    }

}
