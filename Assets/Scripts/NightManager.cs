using UnityEngine;
using UnityEngine.UI;

public class NightManager : MonoBehaviour
{
    public enum GameState { Playing, NightComplete }

    [Header("Assign in Inspector")]
    public Slider progressBar;               // drag NightProgressBar here

    [Header("Night settings")]
    public int currentNight = 1;
    public float[] nightDistances = { 1000f };   // metres. Element 0 = Night 1, Element 1 = Night 2...

    public GameState State { get; private set; } = GameState.Playing;
    public float DistanceTravelled { get; private set; }
    public float DistanceNeeded { get; private set; }

    Transform player;
    float startZ;
    PlayerMovement playerMovement;
    TileManager tileManager;

    void Start()
    {
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        tileManager = FindAnyObjectByType<TileManager>();

        if (playerMovement != null)
        {
            player = playerMovement.transform;
            startZ = player.position.z;
        }
        else
        {
            Debug.LogError("NightManager could not find Johnny!");
        }

        if (progressBar == null)
            Debug.LogError("NightManager: please drag NightProgressBar into the Progress Bar box.");

        SetupNight();
    }

    void SetupNight()
    {
        // Pick this night's distance (uses the last one if there are not enough entries)
        int index = Mathf.Clamp(currentNight - 1, 0, nightDistances.Length - 1);
        DistanceNeeded = nightDistances[index];

        DistanceTravelled = 0f;
        if (progressBar != null) progressBar.value = 0f;
    }

    void Update()
    {
        if (State != GameState.Playing || player == null) return;

        // How far has Johnny run since the night started?
        DistanceTravelled = player.position.z - startZ;

        // Fill the bar (0 = start, 1 = finished)
        float progress = Mathf.Clamp01(DistanceTravelled / DistanceNeeded);
        if (progressBar != null) progressBar.value = progress;

        if (progress >= 1f) CompleteNight();
    }

    void CompleteNight()
    {
        State = GameState.NightComplete;
        Debug.Log("NIGHT " + currentNight + " COMPLETE!");

        // Stop Johnny and stop the tiles (and their obstacles) from recycling
        if (playerMovement != null) playerMovement.enabled = false;
        if (tileManager != null) tileManager.enabled = false;

        // Is this the last night?
        bool lastNight = currentNight >= nightDistances.Length;

        if (lastNight)
        {
            VictoryScreen victory = FindAnyObjectByType<VictoryScreen>();
            if (victory != null)
            {
                victory.Show();
                return;
            }
        }

        // Not the last night: show the Night Complete screen
        NightCompleteScreen screen = FindAnyObjectByType<NightCompleteScreen>();
        if (screen != null)
            screen.Show(currentNight);
        else
            Time.timeScale = 0f;
    }

    // Called by the Continue button
    public void StartNextNight()
    {
        currentNight++;
        State = GameState.Playing;

        if (player != null) startZ = player.position.z;
        SetupNight();

        if (playerMovement != null) playerMovement.enabled = true;
        if (tileManager != null) tileManager.enabled = true;

        // Refill the lantern
        LanternController lantern = FindAnyObjectByType<LanternController>();
        if (lantern != null) lantern.currentEnergy = lantern.maxEnergy;

        // Fresh score and counters for the new night
        if (ScoreManager.Instance != null) ScoreManager.Instance.ResetForNight();
        if (HUDManager.Instance != null) HUDManager.Instance.ResetForNight();

        Time.timeScale = 1f;
    }
}