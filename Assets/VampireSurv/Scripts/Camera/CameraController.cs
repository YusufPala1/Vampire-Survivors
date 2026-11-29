using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraController : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed;
    public Vector3 offset = new Vector3(0, 0, -10);
    private void LateUpdate()
    {
        if (player == null) return;

        Vector3 desiredPosition = new Vector3(player.position.x + offset.x, player.position.y + offset.y, offset.z);

        // Lerp ile pürüzsüz yumuşak geçiş
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        transform.position = smoothedPosition;
    }
}
