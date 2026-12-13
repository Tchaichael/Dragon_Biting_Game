using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(DragonTailBite), typeof(PlayerInputManager))]
public sealed class DragonRoundResults : MonoBehaviour
{
    [SerializeField] private BlueDragonIconGroup redIcons;
    [SerializeField] private BlueDragonIconGroup blueIcons;
    [SerializeField] private GameObject redWinPanel;
    [SerializeField] private GameObject blueWinPanel;
    [SerializeField] private GameObject drawPanel;
    [SerializeField] private bool useCountdownFont = true;

    [SerializeField] private Image progressBarBack;
    [SerializeField] private Image progressBar;
    [SerializeField] private ParticleSystem blueParticles;
    [SerializeField] private ParticleSystem redParticles;
    [SerializeField] private AudioSource stealAudioSource;
    [SerializeField] private AudioClip subsequentStealSound;
    private bool hasRecordedBite;

    private DragonTailBite bite;
    private int redScore;
    private int blueScore;
    private bool ended;
    private float timeScaleBeforeEnding;

    private bool blueScoring = false;

    public TMP_FontAsset countdownFont;

    [SerializeField] private float winTimer = 15;

    private float barFilling;

    public static DragonRoundResults Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        redIcons.ShowScore(0);
        blueIcons.ShowScore(0);
        redWinPanel.SetActive(false);
        blueWinPanel.SetActive(false);
        drawPanel.SetActive(false);
        bite = GetComponent<DragonTailBite>();
        bite.BiteSucceeded += RecordBite;
    }

    private void FixedUpdate()
    {
        if (!blueScoring)
        {
            winTimer += 1 * Time.deltaTime;
        }
        else
        {
            winTimer -= 1 * Time.deltaTime;
        }

        if(winTimer <= 0 || winTimer >= 30)
        {
            ShowEnding(countdownFont);
        }

        barFilling = winTimer / 30;

        progressBar.fillAmount = barFilling;


        var rotationVar = Quaternion.Euler(0,0,-((15-winTimer)*0.2f));
        progressBar.transform.rotation = rotationVar;
        progressBarBack.transform.rotation = rotationVar;
    }

    private void OnDestroy()
    {
        if (bite != null)
            bite.BiteSucceeded -= RecordBite;
        if (ended && Time.timeScale == 0f)
            Time.timeScale = timeScaleBeforeEnding;
    }

    public void RecordBite(bool isBlue)
    {
        blueScoring = isBlue;
        ParticleSystem fireworks = isBlue ? blueParticles : redParticles;
        fireworks.Play();
        if (stealAudioSource != null)
        {
            if (!hasRecordedBite)
                stealAudioSource.Play();
            else if (subsequentStealSound != null)
                stealAudioSource.PlayOneShot(subsequentStealSound);
        }

        hasRecordedBite = true;
        //if (isBlue)
        //    blueIcons.ShowScore(++blueScore);
        //else
        //    redIcons.ShowScore(++redScore);
    }

    public void Replay()
    {
        if (!ended)
            return;

        Time.timeScale = timeScaleBeforeEnding;
        SceneManager.LoadScene("MainMenu");
    }

    public void ShowEnding(TMP_FontAsset font)
    {
        if (ended)
            return;

        ended = true;
        bite.enabled = false;
        GetComponent<PlayerInputManager>().DisableJoining();
        timeScaleBeforeEnding = Time.timeScale;
        Time.timeScale = 0f;

        GameObject resultPanel = drawPanel;
        if (winTimer >= 15)
            resultPanel = redWinPanel;
        else if (winTimer < 15)
            resultPanel = blueWinPanel;

        if (useCountdownFont && font != null)
        {
            TMP_Text title = resultPanel.GetComponentInChildren<TMP_Text>(true);
            if (title != null)
                title.font = font;
        }

        resultPanel.SetActive(true);
    }
}
