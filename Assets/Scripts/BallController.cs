using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Ball Physics")]
    public float maxVelocity = 20f;
    public float dragFactor = 0.98f;
    public float bounciness = 0.7f;
    
    private Rigidbody rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        rb.mass = 0.45f;
        rb.linearDamping = 0.5f;
        rb.angularDamping = 0.5f;
        
        PhysicsMaterial bouncyMaterial = new PhysicsMaterial("BallPhysics");
        bouncyMaterial.bounciness = bounciness;
        bouncyMaterial.frictionCombine = PhysicsMaterialCombine.Minimum;
        bouncyMaterial.bounceCombine = PhysicsMaterialCombine.Maximum;
        
        SphereCollider collider = GetComponent<SphereCollider>();
        if (collider != null)
        {
            collider.material = bouncyMaterial;
        }
    }
    
    void FixedUpdate()
    {
        ClampVelocity();
        ApplyCustomDrag();
    }
    
    void ClampVelocity()
    {
        if (rb.linearVelocity.magnitude > maxVelocity)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxVelocity;
        }
    }
    
    void ApplyCustomDrag()
    {
        rb.linearVelocity *= dragFactor;
    }

    public void ResetBall(Vector3 position)
    {
        transform.position = position;

        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

}
