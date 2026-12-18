
using UnityEngine;

public class LanternController : MonoBehaviour
{
    [Header("Lantern Energy")]
    public float maxEnergy = 100f;
    public float currentEnergy = 100f;
    public float drainRate = 5f;

    [Header("Lantern Light")]
    public float maxIntensity = 9f;
    public float maxRange = 30f;

    private Light lanternLight;

    void Start()
    {
        // Get the Light component on this object.
        lanternLight = GetComponent<Light>();

        if (lanternLight == null)
        {
            Debug.LogError("LanternLight is missing its Light component!");
            return;
        }

        UpdateLight();
    }

    void Update()
    {
        // Gradually drain lantern energy while the game is running.
        if (currentEnergy > 0f)
        {
            currentEnergy -= drainRate * Time.deltaTime;
            currentEnergy = Mathf.Clamp(currentEnergy, 0f, maxEnergy);

            UpdateLight();
        }
    }

    public void LoseEnergy(float amount)
    {
        // Reduce energy when Johnny hits an obstacle.
        currentEnergy = Mathf.Clamp(currentEnergy - amount, 0f, maxEnergy);

        UpdateLight();

        Debug.Log("Lantern energy: " + currentEnergy);
    }

    public void RestoreEnergy(float amount)
    {
        // Increase lantern energy without exceeding the maximum.
        currentEnergy = Mathf.Clamp(currentEnergy + amount, 0f, maxEnergy);

        // Update the lantern's brightness and range.
        UpdateLight();

        Debug.Log("Firefly collected! Lantern energy: " + currentEnergy);
    }


    void UpdateLight()
    {
        if (lanternLight == null) return;

        // Calculate how much energy the lantern has left.
        float energyPercentage = currentEnergy / maxEnergy;

        // Reduce brightness and light range as energy decreases.
        lanternLight.intensity = maxIntensity * energyPercentage;
        lanternLight.range = maxRange * energyPercentage;
    }
}
