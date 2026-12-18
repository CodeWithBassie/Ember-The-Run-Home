using UnityEngine;

public class TileManager : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public Transform player;
    public Transform[] groundTiles;

    [Header("Settings")]
    public float tileLength = 10f;
    public float recycleDistance = 50f;


    void Update()
    {
        // Check that the player and Ground tiles are assigned
        if (player == null || groundTiles == null || groundTiles.Length == 0)
            return;


        // Loop through every Ground tile
        for (int i = 0; i < groundTiles.Length; i++)
        {
            // Skip any empty tile references
            if (groundTiles[i] == null)
                continue;


            // Check whether the tile is far behind Johnny
            if (groundTiles[i].position.z < player.position.z - recycleDistance)
            {
                // Move the old tile to the front.
                float furthestZ = GetFurthestTileZ();

                groundTiles[i].position = new Vector3(
                    groundTiles[i].position.x,
                    groundTiles[i].position.y,
                    furthestZ + tileLength
                );

                // Generate new obstacles.
                TileObstacleSpawner obstacleSpawner =
                    groundTiles[i].GetComponent<TileObstacleSpawner>();

                if (obstacleSpawner != null)
                {
                    obstacleSpawner.GenerateObstacles();
                }
                else
                {
                    Debug.LogWarning(
                        "This Ground tile does not have a TileObstacleSpawner!",
                        groundTiles[i]
                    );
                }

                // Generate new fireflies.
                FireflySpawner fireflySpawner =
                    groundTiles[i].GetComponent<FireflySpawner>();

                if (fireflySpawner != null)
                {
                    fireflySpawner.GenerateFireflies();
                }
            }
        }
    }


    // Find the Ground tile furthest ahead
    float GetFurthestTileZ()
    {
        float maxZ = -Mathf.Infinity;

        foreach (Transform tile in groundTiles)
        {
            if (tile != null && tile.position.z > maxZ)
            {
                maxZ = tile.position.z;
            }
        }

        return maxZ;
    }
}