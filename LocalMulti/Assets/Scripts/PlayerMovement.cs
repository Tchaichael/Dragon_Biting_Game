using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    private Controls controls;
    private Rigidbody2D rb;
    private Vector2 tempVelocity;

    private Vector2 playerPos;

    private float velocity;
    private float shotTimer;

    private bool canShoot;

    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private float fireRate;

    [SerializeField] private float speed;

    [SerializeField] private float asteroidTurnSpeed;

    [SerializeField] private float asteroidSpeed;

    [SerializeField] private float shipSpawnX;

    [SerializeField] private float asteroidSpawnX;


    private void Awake()
    {
        controls = GetComponent<Controls>();
        rb = GetComponent<Rigidbody2D>();
        canShoot = true;

        if (controls.asteroid == true)
        {
            this.gameObject.transform.rotation = Quaternion.Euler(0f, 0f, 180);
        }
    }

    

    // Update is called once per frame
    private void FixedUpdate()
    {
        Vector2 clampedMove = Vector2.ClampMagnitude(controls.Move(), 1f);
        //velocity = controls.Move().normalized * speed;

        tempVelocity = controls.Move();

        velocity = tempVelocity.y;


        if (controls.asteroid == false)  //Spaceship control
        {
            //rb.MovePosition(rb.position + new Vector2(0,(velocity * speed) * Time.fixedDeltaTime));
            rb.rotation = (rb.rotation + (velocity * 50) * Time.fixedDeltaTime * asteroidTurnSpeed);
            //rb.AddRelativeForceX(-speed * Time.fixedDeltaTime);
            rb.MovePosition(rb.position + new Vector2(Mathf.Cos(rb.rotation * Mathf.Deg2Rad), Mathf.Sin(rb.rotation * Mathf.Deg2Rad)) * asteroidSpeed / 2 * Time.fixedDeltaTime);

        }
        else   //asteroid control
        {
            rb.rotation = (rb.rotation + (velocity * -50) * Time.fixedDeltaTime * asteroidTurnSpeed);
            //rb.AddRelativeForceX(-speed * Time.fixedDeltaTime);
            rb.MovePosition(rb.position + new Vector2(Mathf.Cos(rb.rotation * Mathf.Deg2Rad), Mathf.Sin(rb.rotation * Mathf.Deg2Rad)) * asteroidSpeed/2 * Time.fixedDeltaTime);
        }

        playerPos = rb.position;

        if(playerPos.x < -20f)  //respawn when going out of border (should probably be a variable)
        {
            Respawn();
        }


        if (canShoot == false)
        {
            shotTimer += Time.deltaTime;
            if (shotTimer > fireRate)
            {
                canShoot = true;
                shotTimer = 0;
            }
        }




        //Debug.Log(rb.rotation);
    }

    void Update()
    {

        

        //if (controls.Shoot() == true)
        //{
        //    if (controls.asteroid == false)
        //    {
        //        if (canShoot == true)
        //        {
        //            Debug.Log("shot");
        //            Shooting();
        //            canShoot = false;
        //        }
                
        //    }
        //}
        
    }

    

    public void CheckClass() //checking spawn for different type of player
    {
        if (controls.asteroid == true)
        {
            rb.transform.position = new Vector2(asteroidSpawnX, 0f);
        }
        else
        {
            rb.transform.position = new Vector2(shipSpawnX, 0f);
        }
    }

    private void Shooting()
    {
        GameObject bullet = Instantiate(bulletPrefab, new Vector2(rb.position.x + 1, rb.position.y), Quaternion.identity);
    }

    

    private void Respawn()
    {
        if (controls.gameManager.asteroidLeft <= 0)
        {
            Destroy(gameObject);
        }
        rb.transform.position = new Vector2(asteroidSpawnX, (Random.Range(-9, 9)));
    }


    void OnTriggerEnter2D(Collider2D collision)   //collide with player or bullet
    {
        print("contacted");
        //if (controls.asteroid == true)
        //{
        if (collision.gameObject.CompareTag("Player"))  //hit player
            {
                //Respawn();
                //controls.gameManager.shipLives--;
                //Debug.Log("Lives: " + controls.gameManager.shipLives);
                //if (controls.gameManager.shipLives <= 0)
                //{
                //    Destroy(collision.gameObject);
                //}
                print("hi");
                controls.asteroid = false;
                collision.gameObject.GetComponent<Controls>().asteroid = true;


            }
            //else if (collision.gameObject.CompareTag("Bullet"))  //hit bullet
            //{
            //    Destroy(collision.gameObject);
            //    controls.gameManager.asteroidLeft--;
            //    Respawn();
            //    Debug.Log("Asteroids Remain: " + controls.gameManager.asteroidLeft);

            //}
        //}

        
    }



}
