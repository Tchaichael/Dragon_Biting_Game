using Unity.VisualScripting;
using UnityEngine;

public class LookAtScript : MonoBehaviour
{
    [SerializeField] GameObject target;

    private Controls controls;
    void Awake()
    {
        controls = this.gameObject.transform.parent.gameObject.GetComponent<Controls>();

        if(controls.asteroid == true)
        {
            this.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 direction = target.transform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        print(angle);

        this.gameObject.SetActive(!controls.asteroid);
    }
}
