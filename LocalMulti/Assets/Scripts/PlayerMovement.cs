using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    private Controls controls;
    private Rigidbody2D rb;
    private Vector2 tempVelocity;

    private Vector2 playerPos;

    private float velocity;
    private float shotTimer; //this too bro

    private bool canShoot; //this three

    [SerializeField] private GameObject bulletPrefab; //i need to remove this

    [SerializeField] private float fireRate;

    [SerializeField] private float speed;

    [SerializeField] private float asteroidTurnSpeed;

    [SerializeField] private float asteroidSpeed;

    [SerializeField] private float shipSpawnX;

    [SerializeField] private float asteroidSpawnX;

    [SerializeField] int bodyParts = 5;

    [SerializeField] GameObject bodyPartPrefab;

    [SerializeField] Sprite tailPrefab;

    List <GameObject> dragonBody = new List<GameObject>();

    [SerializeField] private float distanceBetween = .2f;

    float countUp = 0;


    private void Awake()
    {
        Debug.Log("hi");
        controls = GetComponent<Controls>();
        rb = GetComponent<Rigidbody2D>();
        canShoot = true;

        dragonBody.Add(this.gameObject);

        if (controls.asteroid == true) //this is just checking if player two i should really rename it
        {
            this.gameObject.transform.rotation = Quaternion.Euler(0f, 0f, 180);
        }

        StartCoroutine(CreateBodyParts());
    }



    // FIXED update is not called once per frame :3
    private void FixedUpdate()
    {
        

        //if (bodyParts.Count > 0)
        //{
        //    CreateBodyParts();
        //}

        Vector2 clampedMove = Vector2.ClampMagnitude(controls.Move(), 1f);
        //velocity = controls.Move().normalized * speed;

        tempVelocity = controls.Move();

        velocity = tempVelocity.y;


        if (controls.asteroid == false)  //player one
        {
            //rb.MovePosition(rb.position + new Vector2(0,(velocity * speed) * Time.fixedDeltaTime));
            rb.rotation = (rb.rotation + (velocity * 50) * Time.fixedDeltaTime * asteroidTurnSpeed);
            //rb.AddRelativeForceX(-speed * Time.fixedDeltaTime);
            rb.MovePosition(rb.position + new Vector2(Mathf.Cos(rb.rotation * Mathf.Deg2Rad), Mathf.Sin(rb.rotation * Mathf.Deg2Rad)) * asteroidSpeed / 2 * Time.fixedDeltaTime);

        }
        else   //player two, switchingt directions that's about it
        {
            rb.rotation = (rb.rotation + (velocity * -50) * Time.fixedDeltaTime * asteroidTurnSpeed);
            //rb.AddRelativeForceX(-speed * Time.fixedDeltaTime);
            rb.MovePosition(rb.position + new Vector2(Mathf.Cos(rb.rotation * Mathf.Deg2Rad), Mathf.Sin(rb.rotation * Mathf.Deg2Rad)) * asteroidSpeed/2 * Time.fixedDeltaTime);
        }

        playerPos = rb.position;

        if(playerPos.x < -20f)  //doesn't do anything
        {
            //Respawn();
        }

        BodyPartsMovement();


        //if (canShoot == false)
        //{
        //    shotTimer += Time.deltaTime;
        //    if (shotTimer > fireRate)
        //    {
        //        canShoot = true;
        //        shotTimer = 0;
        //    }
        //}




        //Debug.Log(rb.rotation);
    }

    IEnumerator CreateBodyParts()
    {
        

        yield return new WaitForSeconds(distanceBetween);

        MarkerManager markerM = dragonBody[dragonBody.Count - 1].GetComponent<MarkerManager>();

        //if (countUp == 0)
        //{
        //    markerM.ClearMarkerList();
        //}

        //markerM.ClearMarkerList();

        GameObject temp = Instantiate(bodyPartPrefab, markerM.markerList[0].position, markerM.markerList[0].rotation);
        dragonBody.Add(temp);
        bodyParts--;
        temp.GetComponent<MarkerManager>().ClearMarkerList();
        if (bodyParts > 0)
        {
            StartCoroutine(CreateBodyParts());
        }
        

        //countUp += Time.deltaTime;
        //print("make new bodypart?");
        //if (countUp >= distanceBetween)
        //{
        //    countUp = 0;
        //    StartCoroutine(CreateBodyParts());

        //}

        
    }

    void BodyPartsMovement()
    {
        if (dragonBody.Count > 1)
        {
            for (int i = 1; i < dragonBody.Count; i++)
            {
                MarkerManager markM = dragonBody[i - 1].GetComponent<MarkerManager>();
                dragonBody[i].transform.position = markM.markerList[0].position;
                dragonBody[i].transform.rotation = markM.markerList[0].rotation;
                markM.markerList.RemoveAt(0);

                //if (i == dragonBody.Count - 1)
                //{
                //    dragonBody[i].GetComponent<SpriteRenderer>().sprite = tailPrefab;
                //}
            }
        }
    }

    

    

    

    public void CheckClass() //checking spawn for player one and two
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

    //private void Shooting()
    //{
    //    GameObject bullet = Instantiate(bulletPrefab, new Vector2(rb.position.x + 1, rb.position.y), Quaternion.identity);
    //}

    

    //private void Respawn()
    //{
    //    if (controls.gameManager.asteroidLeft <= 0)
    //    {
    //        Destroy(gameObject);
    //    }
    //    rb.transform.position = new Vector2(asteroidSpawnX, (Random.Range(-9, 9)));
    //}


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
