using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // The character the camera must follow
    public Transform target;

    // The distance between the camera and Johnny
    public Vector3 offset = new Vector3(0f, 3f, -6f);

    void LateUpdate()
    {
        // Check that a target has been assigned
        if (target == null)
        {
            return;
        }

        // Keep the camera behind and above Johnny
        transform.position = target.position + offset;

        // Make the camera look towards Johnny
        transform.LookAt(target.position + Vector3.up * 1.2f);
    }

}
