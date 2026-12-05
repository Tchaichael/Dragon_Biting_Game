using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerReadyBar : MonoBehaviour
{
    private RectTransform rectTransform;
    private ParticleSystem particleSys;

    [SerializeField] private int waitSeconds;
    private float currentWaitSeconds;

    private float startWidth;

    [SerializeField] private KeyCode myKey;

    public bool ready = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        particleSys = GetComponent<ParticleSystem>();

        rectTransform = GetComponent<RectTransform>();
        startWidth = rectTransform.rect.width;

        currentWaitSeconds = waitSeconds;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(myKey) && !ready) {
            particleSys.Play();
            var em = particleSys.emission;
            
            
            
            Debug.Log("w pressed");
            currentWaitSeconds -= Time.deltaTime;
            //print(currentWaitSeconds);

            em.rateOverTime = 200 - 40*currentWaitSeconds;

            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,startWidth*(currentWaitSeconds/waitSeconds));

            if (currentWaitSeconds <= 0) {
                ready = true;
                //Destroy(gameObject);
            }
        }

        if (Input.GetKeyUp(myKey) && !ready) {
            particleSys.Stop();
            currentWaitSeconds = waitSeconds;
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,startWidth);
        }
    }

}
