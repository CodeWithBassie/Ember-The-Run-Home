using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VictoryScreen : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public GameObject victoryPanel;      // drag VictoryPanel here
    public Button playAgainButton;       // drag PlayAgainButton here
    public AudioClip victorySound;       // optional, can stay empty

    [Header("Daylight")]
    public float transitionSeconds = 2f;
    public float daylightIntensity = 1.5f;
    public Color daylightColor = new Color(1f, 0.93f, 0.75f);
    public Color daylightAmbient = new Color(0.8f, 0.8f, 0.75f);
    public float daylightAmbientIntensity = 1.5f;

    bool shown = false;
    CanvasGroup group;
    Light sunLight;

    void Start()
    {
        if (victoryPanel != null)
        {
            group = victoryPanel.GetComponent<CanvasGroup>();
            victoryPanel.SetActive(false);
        }

        if (playAgainButton != null)
            playAgainButton.onClick.AddListener(PlayAgain);

        // Find the Directional Light (the "sun")
        foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (l.type == LightType.Directional) { sunLight = l; break; }
        }
    }

    public void Show()
    {
        if (shown || victoryPanel == null) return;
        shown = true;

        // Freeze the game and stop Johnny
        Time.timeScale = 0f;
        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null) pm.enabled = false;

        // The creature disappears in the daylight
        Pursuer creature = FindAnyObjectByType<Pursuer>();
        if (creature != null) creature.gameObject.SetActive(false);

        // Hide the HUD
        TitleScreen ts = FindAnyObjectByType<TitleScreen>();
        if (ts != null && ts.hudPanel != null) ts.hudPanel.SetActive(false);

        // Victory sound (if you added one)
        if (victorySound != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(victorySound, Camera.main.transform.position);

        if (group != null) group.alpha = 0f;
        victoryPanel.SetActive(true);
        StartCoroutine(DaylightRoutine());
    }

    IEnumerator DaylightRoutine()
    {
        // Remember how dark the forest is now
        float startIntensity = (sunLight != null) ? sunLight.intensity : 0f;
        Color startColor = (sunLight != null) ? sunLight.color : Color.white;
        Color startAmbient = RenderSettings.ambientLight;
        float startAmbientIntensity = RenderSettings.ambientIntensity;

        for (float t = 0f; t < transitionSeconds; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / transitionSeconds);

            if (sunLight != null)
            {
                sunLight.intensity = Mathf.Lerp(startIntensity, daylightIntensity, k);
                sunLight.color = Color.Lerp(startColor, daylightColor, k);
            }
            RenderSettings.ambientLight = Color.Lerp(startAmbient, daylightAmbient, k);
            RenderSettings.ambientIntensity = Mathf.Lerp(startAmbientIntensity, daylightAmbientIntensity, k);

            if (group != null) group.alpha = k;
            yield return null;
        }

        if (group != null) group.alpha = 1f;
    }

    void PlayAgain()
    {
        // Go back to the title screen
        TitleScreen.skipTitleNextLoad = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}