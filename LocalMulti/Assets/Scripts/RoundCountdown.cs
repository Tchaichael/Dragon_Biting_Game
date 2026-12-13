using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[DefaultExecutionOrder(200)]
public sealed class RoundCountdown : MonoBehaviour
{
    [SerializeField, Min(1f)] private float duration = 90f;
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private DragonRoundResults roundResults;

    private double endTime;
    private int displayedSeconds = -1;
    private bool started;

    private void Start()
    {
        ShowTime(Mathf.CeilToInt(duration));

        roundResults.countdownFont = countdownText.font;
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
        roundResults.ShowEnding(countdownText.font);
    }

    private void ShowTime(int seconds)
    {
        if (seconds == displayedSeconds)
            return;

        displayedSeconds = seconds;
        countdownText.text = seconds.ToString();
    }
}
