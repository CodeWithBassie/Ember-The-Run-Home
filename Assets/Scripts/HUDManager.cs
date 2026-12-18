using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [Header("Assign in Inspector")]
    public Slider lanternBar;          // drag LanternBar here
    public TMP_Text firefliesText;     // drag FirefliesText here
    public TMP_Text nightText;         // drag NightText here

    public int FirefliesCollected { get; private set; }

    LanternController lantern;
    NightManager nightManager;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        lantern = FindAnyObjectByType<LanternController>();
        nightManager = FindAnyObjectByType<NightManager>();

        if (lantern == null) Debug.LogError("HUDManager could not find the LanternController!");

        RefreshTexts();
    }

    void Update()
    {
        // Fill the lantern bar: 1 = full light, 0 = no light
        if (lantern != null && lanternBar != null)
            lanternBar.value = Mathf.Clamp01(lantern.currentEnergy / lantern.maxEnergy);
    }

    public void AddFirefly()
    {
        FirefliesCollected++;
        RefreshTexts();
    }

    // Called when a new night starts
    public void ResetForNight()
    {
        FirefliesCollected = 0;
        RefreshTexts();
    }

    public void RefreshTexts()
    {
        if (firefliesText != null)
            firefliesText.text = "Fireflies: " + FirefliesCollected;

        if (nightText != null && nightManager != null)
            nightText.text = "Night " + nightManager.currentNight;
    }
}