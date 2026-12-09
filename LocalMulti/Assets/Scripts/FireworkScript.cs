using System.Collections;
using UnityEngine;

public class FireworkScript : MonoBehaviour
{
    [SerializeField] private ParticleSystem fireworkParticle;

    [SerializeField] private float speed = 1;
    private float verticalDestination;

    private bool playedFirework = false;

    void Awake()
    {
        verticalDestination = Random.Range(-2, 8);
    }

    private void FixedUpdate()
    {
        if (this.gameObject.transform.position.y >= verticalDestination && !playedFirework)
        {
            PlayFirework();
            playedFirework = true;
        }
        else if (!playedFirework)
        {
            Vector3 tempSpeed = new Vector3(0, speed, 0f);
            this.gameObject.transform.position += tempSpeed * Time.deltaTime;
        }
    }

    void PlayFirework()
    {
        Instantiate(fireworkParticle, transform.position, Quaternion.identity);
        StartCoroutine(Die());
    }

    IEnumerator Die()
    {
        yield return new WaitForSeconds(2f);
        Destroy(this.gameObject);
    }
}
