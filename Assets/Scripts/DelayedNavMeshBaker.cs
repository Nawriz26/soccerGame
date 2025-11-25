using UnityEngine;
using Unity.AI.Navigation;
using System.Collections;

public class DelayedNavMeshBaker : MonoBehaviour
{
    [Header("Auto-Setup")]
    [Tooltip("Automatically bake NavMesh when Play is pressed")]
    public bool autoBakeOnStart = true;
    
    [Header("NavMesh Settings")]
    public CollectObjects collectObjects = CollectObjects.All;
    
    [Header("Timing")]
    [Tooltip("Delay before baking (gives colliders time to initialize)")]
    public float bakeDelay = 0.1f;
    
    private NavMeshSurface surface;
    
    void Start()
    {
        if (autoBakeOnStart)
        {
            StartCoroutine(BakeAfterDelay());
        }
    }
    
    IEnumerator BakeAfterDelay()
    {
        yield return new WaitForSeconds(bakeDelay);
        BakeNavMesh();
    }
    
    [ContextMenu("Bake NavMesh Now")]
    public void BakeNavMesh()
    {
        surface = GetComponent<NavMeshSurface>();
        
        if (surface == null)
        {
            surface = gameObject.AddComponent<NavMeshSurface>();
            Debug.Log("NavMeshSurface component added to " + gameObject.name);
        }
        
        surface.collectObjects = collectObjects;
        
        MeshCollider meshCollider = GetComponent<MeshCollider>();
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        
        if (meshCollider != null && meshFilter != null && meshFilter.sharedMesh != null)
        {
            meshCollider.sharedMesh = meshFilter.sharedMesh;
            Debug.Log("MeshCollider mesh synced with MeshFilter");
        }
        
        surface.BuildNavMesh();
        
        if (surface.navMeshData != null && surface.navMeshData.sourceBounds.size.magnitude > 0)
        {
            Debug.Log("NavMesh successfully baked on " + gameObject.name + "! Size: " + surface.navMeshData.sourceBounds.size);
        }
        else
        {
            Debug.LogWarning("NavMesh baked but appears empty! Check that Field has a valid mesh and collider.");
        }
    }
    
    [ContextMenu("Clear NavMesh")]
    public void ClearNavMesh()
    {
        if (surface != null)
        {
            surface.RemoveData();
            Debug.Log("NavMesh cleared on " + gameObject.name);
        }
    }
}
