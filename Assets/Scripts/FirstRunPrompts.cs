using System;
using System.Collections;
using UnityEngine;

public class FirstRunPrompts : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public CanvasGroup promptsGroup;    // the FirstRunPrompts object (the texts)
    public CanvasGroup dimGroup;        // the DimBackground object

    [Header("Timing")]
    public float fadeInSeconds = 1f;
    public float showSeconds = 10f;     // how long the prompts stay fully visible
    public float fadeOutSeconds = 2f;

    // Remembers that the prompts were already shown, so Retry does not repeat them
    static bool alreadyShown = false;

    // Resets the memory every time you press Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetMemory()
    {
        alreadyShown = false;
    }

    void Start()
    {
        // Hide everything until the player presses Start
        SetAlpha(promptsGroup, 0f);
        SetAlpha(dimGroup, 0f);
    }

    // The title screen asks this: should the prompts show now?
    public bool ShouldShow()
    {
        if (promptsGroup == null || alreadyShown) return false;

        NightManager nightManager = FindAnyObjectByType<NightManager>();
        int night = (nightManager != null) ? nightManager.currentNight : 1;

        return night == 1;
    }

    // The title screen starts the prompts, and gets told when they are finished
    public void Play(Action onFinished)
    {
        StartCoroutine(PlayRoutine(onFinished));
    }

    IEnumerator PlayRoutine(Action onFinished)
    {
        alreadyShown = true;

        // The dim background appears straight away
        SetAlpha(dimGroup, 1f);

        // Fade the texts in
        for (float t = 0f; t < fadeInSeconds; t += Time.unscaledDeltaTime)
        {
            SetAlpha(promptsGroup, t / fadeInSeconds);
            yield return null;
        }
        SetAlpha(promptsGroup, 1f);

        // Stay visible (the game is frozen, so this uses real time)
        yield return new WaitForSecondsRealtime(showSeconds);

        // Fade the texts and the dim background out together
        for (float t = 0f; t < fadeOutSeconds; t += Time.unscaledDeltaTime)
        {
            float a = 1f - (t / fadeOutSeconds);
            SetAlpha(promptsGroup, a);
            SetAlpha(dimGroup, a);
            yield return null;
        }
        SetAlpha(promptsGroup, 0f);
        SetAlpha(dimGroup, 0f);

        // Now Johnny can run
        if (onFinished != null) onFinished();
    }

    void SetAlpha(CanvasGroup group, float value)
    {
        if (group != null) group.alpha = value;
    }
}