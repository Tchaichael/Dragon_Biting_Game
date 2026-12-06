using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;

[DisallowMultipleComponent]
[DefaultExecutionOrder(150)]
public sealed class RoundCountdown : MonoBehaviour
{
    [SerializeField, Min(1f)] private float duration = 90f;
    [SerializeField] private TMP_Text countdownText;

    private static TMP_FontAsset handwrittenFont;
    private double endTime;
    private int displayedSeconds = -1;
    private bool started;

    private void Start()
    {
        if (handwrittenFont == null)
        {
            Font sourceFont = Resources.Load<Font>("CountdownFonts/Chewy-Regular");
            if (sourceFont != null)
            {
                handwrittenFont = TMP_FontAsset.CreateFontAsset(sourceFont, 64, 6,
                    GlyphRenderMode.SDFAA, 256, 256);
            }
        }

        if (handwrittenFont != null)
            countdownText.font = handwrittenFont;

        ShowTime(Mathf.CeilToInt(duration));
    }

    private void Update()
    {
        if (!started)
        {
            if (PlayerInput.GetPlayerByIndex(0) == null || PlayerInput.GetPlayerByIndex(1) == null)
                return;

            endTime = Time.timeAsDouble + duration;
            started = true;
        }

        int remainingSeconds = Mathf.CeilToInt(Mathf.Max(0f, (float)(endTime - Time.timeAsDouble)));
        ShowTime(remainingSeconds);
        if (Time.timeAsDouble < endTime)
            return;

        enabled = false;
        SceneManager.LoadScene("EndScene");
    }

    private void ShowTime(int seconds)
    {
        if (seconds == displayedSeconds)
            return;

        displayedSeconds = seconds;
        countdownText.text = seconds.ToString();
    }
}
