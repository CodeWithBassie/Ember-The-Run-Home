
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerCollision : MonoBehaviour
{
    private LanternController lanternController;

    // Keep track of obstacles Johnny has already hit.
    private HashSet<GameObject> hitObstacles = new HashSet<GameObject>();

    void Start()
    {
        // Find the LanternController on Johnny's child objects.
        lanternController = GetComponentInChildren<LanternController>();

        if (lanternController == null)
        {
            Debug.LogError("Could not find LanternController on Johnny!");
        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Start with the object that has the collider.
        Transform obstacle = hit.collider.transform;

        // Check the object and its parents for the Obstacle tag.
        while (obstacle != null && !obstacle.CompareTag("Obstacle"))
        {
            obstacle = obstacle.parent;
        }

        if (obstacle == null) return;

        GameObject obstacleObject = obstacle.gameObject;

        // Only apply damage once per obstacle.
        if (hitObstacles.Contains(obstacleObject)) return;

        hitObstacles.Add(obstacleObject);

        // Remove 20 energy from the lantern.
        if (lanternController != null)
        {
            lanternController.LoseEnergy(20f);
            Debug.Log("Johnny hit an obstacle! Lantern energy reduced.");
        }
    }
}