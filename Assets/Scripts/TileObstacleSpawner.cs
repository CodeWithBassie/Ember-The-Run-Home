using System.Collections.Generic;
using UnityEngine;

public class TileObstacleSpawner : MonoBehaviour
{
    public GameObject logPrefab;
    public GameObject boulderPrefab;
    public GameObject twistedRootsPrefab;

    public Transform spawnedObstaclesParent;   // not used any more, can stay empty

    public float laneDistance = 1.2f;
    public float tileLength = 10f;
    public float startBuffer = 1f;
    public float endBuffer = 1f;
    public int rowsPerTile = 1;
    public int minObstaclesPerPosition = 1;
    public int maxObstaclesPerPosition = 1;

    [Range(0f, 1f)]
    public float spawnChance = 0.7f;           // 1 = every tile, 0.5 = half the tiles, 0 = none

    public float safeStartDistance = 20f;
    public float rootsLift = 0f;

    float zOffset;
    float groundTopOffset;
    Transform player;
    readonly List<GameObject> spawned = new List<GameObject>();

    void Awake()
    {
        Renderer r = GetComponent<Renderer>();
        if (r != null)
        {
            zOffset = r.bounds.min.z - transform.position.z;
            groundTopOffset = r.bounds.max.y - transform.position.y;
        }

        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null) player = pm.transform;
    }

    void Start() { GenerateObstacles(); }

    bool GetVisualBounds(GameObject obj, out Bounds bounds)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        bounds = new Bounds(obj.transform.position, Vector3.zero);
        if (renderers.Length == 0) return false;

        bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        return true;
    }

    public void GenerateObstacles()
    {
        ClearMyObstacles();

        List<GameObject> availablePrefabs = new List<GameObject>();
        if (logPrefab != null) availablePrefabs.Add(logPrefab);
        if (boulderPrefab != null) availablePrefabs.Add(boulderPrefab);
        if (twistedRootsPrefab != null) availablePrefabs.Add(twistedRootsPrefab);
        if (availablePrefabs.Count == 0)
        {
            Debug.LogError("No obstacle prefabs have been assigned.", this);
            return;
        }

        float usableLength = tileLength - startBuffer - endBuffer;
        if (usableLength <= 0f || rowsPerTile < 1)
        {
            Debug.LogError("The tile is too short for the current spawn settings.", this);
            return;
        }

        float tileStartZ = transform.position.z + zOffset;
        float groundY = transform.position.y + groundTopOffset;
        float rowLength = usableLength / rowsPerTile;

        for (int row = 0; row < rowsPerTile; row++)
        {
            // Sometimes leave this row empty to make bigger gaps
            if (Random.value > spawnChance)
                continue;

            float targetZ = tileStartZ + startBuffer + row * rowLength + rowLength * 0.5f + Random.Range(-1.5f, 1.5f);

            // Keep the area right in front of Johnny clear
            if (player != null && targetZ < player.position.z + safeStartDistance)
                continue;

            int minimumCount = Mathf.Clamp(minObstaclesPerPosition, 1, 2);
            int maximumCount = Mathf.Clamp(maxObstaclesPerPosition, minimumCount, 2);
            int obstacleCount = Random.Range(minimumCount, maximumCount + 1);

            List<int> availableLanes = new List<int>() { 0, 1, 2 };

            for (int i = 0; i < obstacleCount; i++)
            {
                int randomLaneIndex = Random.Range(0, availableLanes.Count);
                int lane = availableLanes[randomLaneIndex];
                availableLanes.RemoveAt(randomLaneIndex);

                float targetX = (lane - 1) * laneDistance;   // -1.2, 0 or 1.2

                GameObject selectedPrefab = availablePrefabs[Random.Range(0, availablePrefabs.Count)];
                float lift = (selectedPrefab == twistedRootsPrefab) ? rootsLift : 0f;

                GameObject newObstacle = Instantiate(
                    selectedPrefab,
                    new Vector3(targetX, groundY, targetZ),
                    selectedPrefab.transform.rotation);

                newObstacle.transform.SetParent(transform, true);
                spawned.Add(newObstacle);

                Bounds b;
                if (GetVisualBounds(newObstacle, out b))
                {
                    Vector3 shift = new Vector3(
                        targetX - b.center.x,
                        (groundY + lift) - b.min.y,
                        targetZ - b.center.z);
                    newObstacle.transform.position += shift;
                }
            }
        }
    }

    void ClearMyObstacles()
    {
        for (int i = spawned.Count - 1; i >= 0; i--)
            if (spawned[i] != null) Destroy(spawned[i]);
        spawned.Clear();
    }
}