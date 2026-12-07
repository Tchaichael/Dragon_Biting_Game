using System;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class DragonHeadAnimation : MonoBehaviour
{
    private const float FramesPerSecond = 8f;
    private const int EntranceRepetitions = 1;
    private const int KeyPressRepetitions = 2;

    [SerializeField] private Sprite[] frames;
    [SerializeField] private Key animationKey = Key.Z;

    public event Action BiteStarted;

    private SpriteRenderer headRenderer;
    private float framePosition;
    private int playbackFrameCount;
    private int firstFrame;
    private bool playingEntrance;
    private bool replayAfterEntrance;

    private void Awake()
    {
        headRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (frames == null || frames.Length == 0)
        {
            enabled = false;
            return;
        }

        playingEntrance = true;
        replayAfterEntrance = false;
        Play(EntranceRepetitions, 0);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        bool pressed = keyboard != null && animationKey != Key.None &&
                       keyboard[animationKey].wasPressedThisFrame;

        if (pressed && playingEntrance)
            replayAfterEntrance = true;
        else if (pressed)
        {
            PlayBite();
            return;
        }

        if (playbackFrameCount == 0)
            return;

        framePosition += Time.deltaTime * FramesPerSecond;
        if (framePosition < playbackFrameCount)
        {
            headRenderer.sprite = frames[(firstFrame + (int)framePosition) % frames.Length];
            return;
        }

        playbackFrameCount = 0;
        playingEntrance = false;
        headRenderer.sprite = frames[0];

        if (replayAfterEntrance)
        {
            replayAfterEntrance = false;
            PlayBite();
        }
    }

    private void PlayBite()
    {
        Play(KeyPressRepetitions, frames.Length - 1);
        BiteStarted?.Invoke();
    }

    private void Play(int repetitions, int startFrame)
    {
        framePosition = 0f;
        playbackFrameCount = repetitions * frames.Length;
        firstFrame = startFrame;
        headRenderer.sprite = frames[firstFrame];
    }
}
