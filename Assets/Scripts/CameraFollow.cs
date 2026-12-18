using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0f, 4.5f, -7f); // Distance behind and above Johnny
    public float smoothSpeed = 0.125f;

    void LateUpdate()
    {
        if (player == null) return;

        // Calculate where the camera should be
        Vector3 desiredPosition = player.position + offset;

        // Smoothly move the camera to that position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // Keep looking at Johnny (optional, but looks better)
        transform.LookAt(player);
    }

}
