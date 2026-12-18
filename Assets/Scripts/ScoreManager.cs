using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("Points")]
    public int pointsPerFirefly = 1;
    public int pointsPerCloseCall = 5;

    [Header("Star rating")]
    public float threeStarPercent = 0.6f;   // more than 60% of available fireflies
    public float twoStarPercent = 0.4f;     // 40% or more

    public int FirefliesCollected { get; private set; }
    public int FirefliesMissed { get; private set; }
    public int CloseCalls { get; private set; }

    // Every firefly Johnny ran past, collected or missed
    public int FirefliesAvailable { get { return FirefliesCollected + FirefliesMissed; } }

    public int Score
    {
        get { return FirefliesCollected * pointsPerFirefly + CloseCalls * pointsPerCloseCall; }
    }

    public int Stars
    {
        get
        {
            float percent = (FirefliesAvailable > 0) ? (float)FirefliesCollected / FirefliesAvailable : 0f;

            if (percent > threeStarPercent) return 3;
            if (percent >= twoStarPercent) return 2;
            return 1;   // survived the night
        }
    }

    void Awake()
    {
        Instance = this;
    }

    public void ResetForNight()
    {
        FirefliesCollected = 0;
        FirefliesMissed = 0;
        CloseCalls = 0;
    }

    public void FireflyCollected() { FirefliesCollected++; }
    public void FireflyMissed() { FirefliesMissed++; }
    public void CloseCall() { CloseCalls++; }
}