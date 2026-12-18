using UnityEngine;

public class FireflyCollectible : MonoBehaviour
{
    public float energyAmount = 5f;
    public float pickupRadius = 0.4f;
    public float passMargin = 1.5f;

    [Header("Audio")]
    public AudioClip pickupSound;

    private bool collected = false;
    private bool missed = false;
    private CharacterController player;
    private LanternController lantern;

    void Start()
    {
        player = FindAnyObjectByType<CharacterController>();
        lantern = FindAnyObjectByType<LanternController>();

        if (player == null)
            Debug.LogError("Firefly could not find Johnny's CharacterController!");
        if (lantern == null)
            Debug.LogError("Firefly could not find the LanternController!");
    }

    void Update()
    {
        if (collected || missed || player == null || lantern == null) return;

        float sqrDistance = player.bounds.SqrDistance(transform.position);

        if (sqrDistance <= pickupRadius * pickupRadius)
        {
            Collect();
            return;
        }

        if (player.transform.position.z - transform.position.z > passMargin)
        {
            missed = true;
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.FireflyMissed();
        }
    }

    void Collect()
    {
        collected = true;

        lantern.RestoreEnergy(energyAmount);

        if (HUDManager.Instance != null)
            HUDManager.Instance.AddFirefly();

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.FireflyCollected();

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        Debug.Log("Johnny collected a firefly!");

        Destroy(gameObject);
    }
}