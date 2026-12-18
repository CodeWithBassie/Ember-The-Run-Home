using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class FireflySpawner : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public GameObject fireflyPrefab;
    public Transform spawnOrigin;
    public Transform spawnedFirefliesParent;
    public Transform spawnedObstaclesParent;

    [Header("Spawn Settings")]
    public float laneDistance = 1.2f;
    public float tileLength = 10f;
    public float startBuffer = 1.5f;
    public float endBuffer = 1.5f;

    [Header("Firefly Settings")]
    public int minFireflies = 2;
    public int maxFireflies = 3;
    public float heightOffset = 1.60f;
    public float minimumObstacleDistance = 1f;
    public float minimumFireflyDistance = 0.5f;

    IEnumerator Start()
    {
        // Wait one frame for the obstacle spawner to generate obstacles.
        yield return null;
        GenerateFireflies();
    }

    public void GenerateFireflies()
    {
        if (spawnOrigin == null || spawnedFirefliesParent == null)
        {
            Debug.LogError("FireflySpawner is missing its spawn references!");
            return;
        }

        if (fireflyPrefab == null)
        {
            Debug.LogError("Firefly prefab has not been assigned!");
            return;
        }

        // Remove the previous fireflies.
        ClearPreviousFireflies();

        // Randomly choose between minFireflies and maxFireflies.
        int minimumCount = Mathf.Max(4, minFireflies);
        int maximumCount = Mathf.Max(minimumCount, maxFireflies);
        int fireflyCount = Random.Range(minimumCount, maximumCount + 1);

        float firstPosition = startBuffer;
        float lastPosition = tileLength - endBuffer;

        if (lastPosition <= firstPosition)
        {
            Debug.LogError("Firefly spawn area is too small!");
            return;
        }

        float totalLength = lastPosition - firstPosition;
        float step = totalLength / fireflyCount;

        // Pick 1 lane for the line, or 50% chance to use a second lane for variety
        int primaryLane = Random.Range(0, 3);
        int secondaryLane = -1;
        if (Random.value > 0.5f)
        {
            secondaryLane = (primaryLane + Random.Range(1, 3)) % 3;
        }

        List<Vector3> placedPositions = new List<Vector3>();
        int spawnedCount = 0;

        for (int i = 0; i < fireflyCount; i++)
        {
            // Evenly space along the tile so there are no huge gaps
            float spawnDistance = firstPosition + (i * step) + (step * 0.5f);

            // Alternate lanes if a secondary lane was chosen, otherwise stay in one line
            int lane = primaryLane;
            if (secondaryLane != -1 && i % 2 == 1)
            {
                lane = secondaryLane;
            }

            float laneOffset = (lane - 1) * laneDistance;

            Vector3 spawnPosition =
                spawnOrigin.position
                + spawnOrigin.forward * spawnDistance
                + spawnOrigin.right * laneOffset
                + spawnOrigin.up * heightOffset;

            // Avoid placing too close to another firefly
            if (IsTooCloseToAnotherFirefly(spawnPosition, placedPositions))
                continue;

            // Avoid placing inside/too close to obstacles
            if (IsTooCloseToObstacle(spawnPosition))
            {
                // Try the other lane if blocked
                int fallbackLane = (lane == primaryLane)
                    ? (primaryLane + 1) % 3
                    : primaryLane;

                float fallbackOffset = (fallbackLane - 1) * laneDistance;

                Vector3 fallbackPosition =
                    spawnOrigin.position
                    + spawnOrigin.forward * spawnDistance
                    + spawnOrigin.right * fallbackOffset
                    + spawnOrigin.up * heightOffset;

                if (IsTooCloseToObstacle(fallbackPosition))
                    continue;

                spawnPosition = fallbackPosition;
            }

            GameObject newFirefly = Instantiate(
                fireflyPrefab,
                spawnPosition,
                spawnOrigin.rotation
            );

            newFirefly.transform.SetParent(spawnedFirefliesParent, true);

            placedPositions.Add(spawnPosition);
            spawnedCount++;
        }

        Debug.Log(
            "Fireflies spawned on " + gameObject.name +
            ": " + spawnedCount + " out of " + fireflyCount
        );
    }

    bool IsTooCloseToAnotherFirefly(
        Vector3 position,
        List<Vector3> placedPositions)
    {
        foreach (Vector3 existingPosition in placedPositions)
        {
            float distance = Vector3.Distance(position, existingPosition);
            if (distance < minimumFireflyDistance)
                return true;
        }
        return false;
    }

    bool IsTooCloseToObstacle(Vector3 position)
    {
        if (spawnedObstaclesParent == null) return false;

        foreach (Transform obstacle in spawnedObstaclesParent)
        {
            Vector2 fireflyPosition = new Vector2(position.x, position.z);
            Vector2 obstaclePosition = new Vector2(obstacle.position.x, obstacle.position.z);
            float distance = Vector2.Distance(fireflyPosition, obstaclePosition);

            if (distance < minimumObstacleDistance)
                return true;
        }
        return false;
    }

    void ClearPreviousFireflies()
    {
        for (int i = spawnedFirefliesParent.childCount - 1; i >= 0; i--)
        {
            Destroy(spawnedFirefliesParent.GetChild(i).gameObject);
        }
    }
}
