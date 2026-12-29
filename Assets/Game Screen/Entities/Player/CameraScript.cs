using UnityEngine;

// Source: Chat GPT
public class CameraFollow : MonoBehaviour
{
    public Transform player;  // Reference to the player's transform
    public Vector3 offset;    // Offset to maintain between the player and the camera

    void Start()
    {
        // Set the initial offset
        offset = transform.position - player.position;
    }

    void LateUpdate()
    {
        // Update camera position to follow the player while ignoring rotation
        // Ensure the camera's rotation remains unchanged (e.g., no rotation)
        transform.SetPositionAndRotation(player.position + offset, Quaternion.identity);
    }
}
