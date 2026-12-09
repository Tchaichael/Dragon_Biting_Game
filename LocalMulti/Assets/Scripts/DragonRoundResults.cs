using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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

    private DragonTailBite bite;
    private int redScore;
    private int blueScore;
    private bool ended;
    private float timeScaleBeforeEnding;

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

    private void OnDestroy()
    {
        if (bite != null)
            bite.BiteSucceeded -= RecordBite;
        if (ended && Time.timeScale == 0f)
            Time.timeScale = timeScaleBeforeEnding;
    }

    public void RecordBite(bool isBlue)
    {
        if (isBlue)
            blueIcons.ShowScore(++blueScore);
        else
            redIcons.ShowScore(++redScore);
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
        if (redScore > blueScore)
            resultPanel = redWinPanel;
        else if (blueScore > redScore)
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
