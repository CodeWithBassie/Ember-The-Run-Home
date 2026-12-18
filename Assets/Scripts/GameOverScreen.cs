using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverScreen : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public GameObject gameOverPanel;     // drag GameOverPanel here
    public TMP_Text firefliesText;       // drag GameOverFireflies here
    public Button retryButton;           // drag RetryButton here

    public float fadeInSeconds = 1.5f;

    bool shown = false;
    CanvasGroup group;

    void Start()
    {
        if (gameOverPanel != null)
        {
            group = gameOverPanel.GetComponent<CanvasGroup>();
            gameOverPanel.SetActive(false);
        }

        if (retryButton != null)
            retryButton.onClick.AddListener(Retry);
    }

    public void Show()
    {
        if (shown || gameOverPanel == null) return;
        shown = true;

        // Freeze the game
        Time.timeScale = 0f;
        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null) pm.enabled = false;

        // Hide the HUD
        TitleScreen ts = FindAnyObjectByType<TitleScreen>();
        if (ts != null && ts.hudPanel != null) ts.hudPanel.SetActive(false);

        // Show how many fireflies were collected
        int count = (HUDManager.Instance != null) ? HUDManager.Instance.FirefliesCollected : 0;
        if (firefliesText != null) firefliesText.text = "Fireflies collected: " + count;

        if (group != null) group.alpha = 0f;
        gameOverPanel.SetActive(true);
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        for (float t = 0f; t < fadeInSeconds; t += Time.unscaledDeltaTime)
        {
            if (group != null) group.alpha = t / fadeInSeconds;
            yield return null;
        }
        if (group != null) group.alpha = 1f;
    }

    void Retry()
    {
        // Restart straight into the run, without the title screen
        TitleScreen.skipTitleNextLoad = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}