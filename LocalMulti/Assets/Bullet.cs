using UnityEngine;

public class Bullet : MonoBehaviour
{

    private Rigidbody2D rb;

    [SerializeField] private float bulletSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 10f);
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + new Vector2(bulletSpeed, 0));
    }

    

}
