using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    public Transform player;
    public Transform ball;
    public Vector3 offset = new Vector3(0f, 15f, -10f);
    public float smoothSpeed = 5f;
    public float ballInfluence = 0.3f;
    
    [Header("Camera Boundaries")]
    public float minX = -20f;
    public float maxX = 20f;
    public float minZ = -30f;
    public float maxZ = 30f;
    
    void LateUpdate()
    {
        if (player == null) return;
        
        Vector3 targetPosition = player.position;
        
        if (ball != null)
        {
            targetPosition = Vector3.Lerp(player.position, ball.position, ballInfluence);
        }
        
        targetPosition += offset;
        
        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.z = Mathf.Clamp(targetPosition.z, minZ, maxZ);
        
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
        
        transform.LookAt(player.position);
    }
}
