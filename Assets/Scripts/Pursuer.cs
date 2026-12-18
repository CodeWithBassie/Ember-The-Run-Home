using UnityEngine;

public class Pursuer : MonoBehaviour
{
    public Transform player;              // found automatically if left empty
    public LanternController lantern;     // found automatically if left empty

    [Header("Distance behind Johnny")]
    public float farDistance = 15f;       // when the lantern is full
    public float nearDistance = 2.5f;     // when the lantern is almost empty
    public float catchDistance = 1.5f;    // this close = Johnny is caught

    [Header("Close calls")]
    public float closeCallDistance = 5f;  // creature this close = danger
    public float escapeDistance = 8f;     // then it falls back this far = close call survived

    [Header("Movement")]
    public float distanceChangeSpeed = 3f;   // how fast it moves closer or further
    public float laneFollowSpeed = 5f;       // how fast it follows Johnny's lane
    public float facingAngle = 0f;           // change to 180 if it runs facing backwards

    float currentDistance;
    float currentX;
    float groundY;
    float offsetX;
    float offsetZ;
    bool gameOver;
    bool wasClose;
    NightManager nightManager;

    void Start()
    {
        if (player == null)
        {
            PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
            if (pm != null) player = pm.transform;
        }
        if (lantern == null) lantern = FindAnyObjectByType<LanternController>();
        nightManager = FindAnyObjectByType<NightManager>();

        if (player == null) Debug.LogError("Pursuer could not find Johnny!");
        if (lantern == null) Debug.LogError("Pursuer could not find the LanternController!");

        groundY = transform.position.y;
        transform.rotation = Quaternion.Euler(0f, facingAngle, 0f);

        // Measure how far the model's real centre is from its pivot
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            offsetX = b.center.x - transform.position.x;
            offsetZ = b.center.z - transform.position.z;
        }

        currentDistance = farDistance;
        if (player != null) currentX = player.position.x;
    }

    void LateUpdate()
    {
        if (gameOver || player == null || lantern == null) return;

        // Stop chasing once the night is finished
        if (nightManager != null && nightManager.State != NightManager.GameState.Playing) return;

        // 0 = no light, 1 = full light
        float energyPercent = Mathf.Clamp01(lantern.currentEnergy / lantern.maxEnergy);

        // Full light = far away. No light = close.
        float targetDistance = Mathf.Lerp(nearDistance, farDistance, energyPercent);
        currentDistance = Mathf.MoveTowards(currentDistance, targetDistance, distanceChangeSpeed * Time.deltaTime);

        // Follow Johnny's lane smoothly
        currentX = Mathf.Lerp(currentX, player.position.x, laneFollowSpeed * Time.deltaTime);

        transform.position = new Vector3(
            currentX - offsetX,
            groundY,
            player.position.z - currentDistance - offsetZ);

        CheckCloseCall();

        // Game over checks
        if (lantern.currentEnergy <= 0f || currentDistance <= catchDistance)
            GameOver();
    }

    void CheckCloseCall()
    {
        if (currentDistance <= closeCallDistance)
        {
            wasClose = true;
        }
        else if (wasClose && currentDistance >= escapeDistance)
        {
            wasClose = false;

            if (ScoreManager.Instance != null)
                ScoreManager.Instance.CloseCall();

            Debug.Log("CLOSE CALL! Bonus points.");
        }
    }

    void GameOver()
    {
        gameOver = true;
        Debug.Log("GAME OVER - the creature caught Johnny!");

        GameOverScreen screen = FindAnyObjectByType<GameOverScreen>();
        if (screen != null)
            screen.Show();
        else
            Time.timeScale = 0f;
    }
}