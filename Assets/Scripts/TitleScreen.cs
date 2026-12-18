using UnityEngine;
using UnityEngine.UI;

public class TitleScreen : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public GameObject titlePanel;     // drag TitleScreen here
    public Button startButton;        // drag StartButton here
    public GameObject hudPanel;       // drag HUD here

    // Retry sets this to true so the player skips the title screen
    public static bool skipTitleNextLoad = false;

    // Resets the memory every time you press Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetMemory()
    {
        skipTitleNextLoad = false;
    }

    PlayerMovement playerMovement;
    FirstRunPrompts firstRunPrompts;

    void Awake()
    {
        playerMovement = FindAnyObjectByType<PlayerMovement>();

        // After Retry: go straight into the run
        if (skipTitleNextLoad)
        {
            skipTitleNextLoad = false;

            if (titlePanel != null) titlePanel.SetActive(false);
            if (hudPanel != null) hudPanel.SetActive(true);
            if (playerMovement != null) playerMovement.enabled = true;

            Time.timeScale = 1f;
            return;
        }

        // Normal start: freeze the game until the run begins
        if (playerMovement != null) playerMovement.enabled = false;

        Time.timeScale = 0f;

        if (titlePanel != null) titlePanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
    }

    void Start()
    {
        // FirstRunPrompts sits on the same UIManager object
        firstRunPrompts = GetComponent<FirstRunPrompts>();

        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
        else
            Debug.LogError("TitleScreen: please drag StartButton into the Start Button box.");
    }

    void StartGame()
    {
        if (titlePanel != null) titlePanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);

        // Show the first-run prompts if needed. Johnny stays frozen until they finish.
        if (firstRunPrompts != null && firstRunPrompts.ShouldShow())
            firstRunPrompts.Play(BeginRun);
        else
            BeginRun();
    }

    // Johnny starts running
    void BeginRun()
    {
        if (playerMovement != null) playerMovement.enabled = true;

        Time.timeScale = 1f;
    }
}