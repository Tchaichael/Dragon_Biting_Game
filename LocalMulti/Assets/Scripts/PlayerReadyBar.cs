using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class PlayerReadyBar : MonoBehaviour
{
    [SerializeField] private RectTransform rectTransform;
    private ParticleSystem particleSys;
    private Animator animator;
    private TMP_Text TMP;

    [SerializeField] private int waitSeconds;
    private float currentWaitSeconds;

    private float startWidth;

    [SerializeField] private KeyCode myKey;

    public bool ready = false;

    [SerializeField] private string readyText;

    [SerializeField] private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        particleSys = GetComponent<ParticleSystem>();

        //rectTransform = GetComponent<RectTransform>();
        startWidth = rectTransform.rect.width;

        animator = GetComponent<Animator>();
        TMP = gameObject.transform.GetChild(1).gameObject.GetComponent<TMP_Text>();

        currentWaitSeconds = waitSeconds;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(myKey)) {
            particleSys.Play();
            
            if (ready) {
                return;
            }
            
            audioSource.Play();
            animator.SetBool("working",true);
        }

        if (Input.GetKey(myKey) && !ready) {

            //Debug.Log("w pressed");
            currentWaitSeconds -= Time.deltaTime;
            //print(currentWaitSeconds);

            var em = particleSys.emission;
            em.rateOverTime = 150 - (20 * currentWaitSeconds);

            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,startWidth/(waitSeconds/currentWaitSeconds));

            if (currentWaitSeconds <= 0) {
                ready = true;
                animator.SetTrigger("finished");
                TMP.text = readyText;
                //Destroy(gameObject);
            }
        }

        if (Input.GetKeyUp(myKey)) {
            particleSys.Stop();

            var em = particleSys.emission;

            if (ready) {
                em.rateOverTime = 150;
                return;
            }

            em.rateOverTime = 5;
            animator.SetBool("working",false);

            currentWaitSeconds = waitSeconds;
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,startWidth);
        }
    }

}
