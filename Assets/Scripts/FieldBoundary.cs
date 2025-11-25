using UnityEngine;

public class FieldBoundary : MonoBehaviour
{
    [Header("Boundary Settings")]
    public Vector3 fieldMin = new Vector3(-25f, 0f, -50f);
    public Vector3 fieldMax = new Vector3(25f, 10f, 50f);
    public bool keepBallInBounds = true;
    public bool keepPlayersInBounds = true;
    
    private Transform ballTransform;
    private Transform playerTransform;
    private Transform aiTransform;
    
    void Start()
    {
        GameObject ball = GameObject.FindGameObjectWithTag("Ball");
        if (ball != null) ballTransform = ball.transform;
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
        
        GameObject ai = GameObject.FindGameObjectWithTag("AI");
        if (ai != null) aiTransform = ai.transform;
    }
    
    void LateUpdate()
    {
        if (keepBallInBounds && ballTransform != null)
        {
            ClampPosition(ballTransform);
        }
        
        if (keepPlayersInBounds)
        {
            if (playerTransform != null) ClampPosition(playerTransform);
            if (aiTransform != null) ClampPosition(aiTransform);
        }
    }
    
    void ClampPosition(Transform target)
    {
        Vector3 pos = target.position;
        pos.x = Mathf.Clamp(pos.x, fieldMin.x, fieldMax.x);
        pos.y = Mathf.Clamp(pos.y, fieldMin.y, fieldMax.y);
        pos.z = Mathf.Clamp(pos.z, fieldMin.z, fieldMax.z);
        target.position = pos;
    }
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = (fieldMin + fieldMax) / 2f;
        Vector3 size = fieldMax - fieldMin;
        Gizmos.DrawWireCube(center, size);
    }
}
