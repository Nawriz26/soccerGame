using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController_Complete : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float rotationSpeed = 10f;
    
    [Header("Ball Interaction")]
    public float kickForce = 15f;
    public float passForce = 10f;
    public float kickRange = 2f;
    public LayerMask ballLayer;
    
    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float staminaDrainRate = 20f;
    public float staminaRegenRate = 15f;
    
    [Header("Debug")]
    public bool showDebugLogs = true;
    
    private Vector2 moveInput;
    private bool isSprinting = false;
    private float currentStamina;
    private Rigidbody rb;
    private Transform ballTransform;
    private PlayerInput playerInput;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("PlayerController: No Rigidbody found!");
        }
        
        playerInput = GetComponent<PlayerInput>();
        if (playerInput == null)
        {
            Debug.LogError("PlayerController: No PlayerInput found!");
        }
        
        currentStamina = maxStamina;
        
        GameObject ball = GameObject.FindGameObjectWithTag("Ball");
        if (ball != null)
        {
            ballTransform = ball.transform;
            if (showDebugLogs) Debug.Log("✓ Player found ball!");
        }
        else
        {
            Debug.LogWarning("Ball not found with tag 'Ball'");
        }
        
        if (showDebugLogs) Debug.Log("✓ PlayerController initialized!");
    }
    
    void Update()
    {
        CheckSprintInput();
        HandleStamina();
    }
    
    void CheckSprintInput()
    {
        if (playerInput != null)
        {
            var sprintAction = playerInput.actions["Sprint"];
            if (sprintAction != null)
            {
                bool newSprintState = sprintAction.IsPressed();
                
                if (newSprintState != isSprinting)
                {
                    isSprinting = newSprintState;
                    
                    if (showDebugLogs)
                    {
                        Debug.Log($"🏃 Sprint {(isSprinting ? "STARTED ✓" : "STOPPED ✗")} | Stamina: {currentStamina:F1}");
                    }
                }
            }
        }
    }
    
    void FixedUpdate()
    {
        HandleMovement();
    }
    
    void HandleMovement()
    {
        if (moveInput.magnitude > 0.1f)
        {
            float speed = (isSprinting && currentStamina > 0) ? sprintSpeed : moveSpeed;
            Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
            
            Vector3 newPosition = rb.position + moveDirection * speed * Time.fixedDeltaTime;
            rb.MovePosition(newPosition);
            
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
    }
    
    void HandleStamina()
    {
        if (isSprinting && moveInput.magnitude > 0.1f && currentStamina > 0)
        {
            currentStamina -= staminaDrainRate * Time.deltaTime;
            currentStamina = Mathf.Max(currentStamina, 0);
            
            if (showDebugLogs && Time.frameCount % 30 == 0)
            {
                Debug.Log($"⚡ DRAINING: Sprint={isSprinting} | Moving={moveInput.magnitude > 0.1f} | Stamina={currentStamina:F1}");
            }
        }
        else if (!isSprinting && currentStamina < maxStamina)
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
            currentStamina = Mathf.Min(currentStamina, maxStamina);
            
            if (showDebugLogs && Time.frameCount % 60 == 0 && currentStamina < maxStamina)
            {
                Debug.Log($"♻️ REGENERATING: Sprint={isSprinting} | Stamina={currentStamina:F1}");
            }
        }
    }
    
    bool IsBallInRange()
    {
        if (ballTransform == null)
        {
            GameObject ball = GameObject.FindGameObjectWithTag("Ball");
            if (ball != null) ballTransform = ball.transform;
        }
        
        if (ballTransform == null) return false;
        
        float distance = Vector3.Distance(transform.position, ballTransform.position);
        return distance <= kickRange;
    }
    
    void KickBall(float force)
    {
        if (!IsBallInRange())
        {
            if (showDebugLogs)
            {
                float distance = ballTransform != null ? 
                    Vector3.Distance(transform.position, ballTransform.position) : 999f;
                Debug.Log($"Ball not in range! Distance: {distance:F1} | Range: {kickRange}");
            }
            return;
        }
        
        GameObject ball = ballTransform.gameObject;
        Rigidbody ballRb = ball.GetComponent<Rigidbody>();
        
        if (ballRb != null)
        {
            Vector3 kickDirection = transform.forward;
            ballRb.AddForce(kickDirection * force, ForceMode.Impulse);
            
            if (showDebugLogs)
            {
                Debug.Log($"⚽ BALL KICKED! Force: {force} | Direction: {kickDirection}");
            }
        }
        else
        {
            Debug.LogError("Ball has no Rigidbody!");
        }
    }
    
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    
    public void OnSprint(InputValue value)
    {
        bool wasSprintingBefore = isSprinting;
        isSprinting = value.isPressed;
        
        if (showDebugLogs && wasSprintingBefore != isSprinting)
        {
            Debug.Log($"🏃 Sprint {(isSprinting ? "PRESSED ✓" : "RELEASED ✗")} | isPressed={value.isPressed} | Stamina: {currentStamina:F1}");
        }
    }
    
    public void OnShoot(InputValue value)
    {
        if (value.isPressed)
        {
            if (showDebugLogs) Debug.Log("🎮 OnShoot called!");
            KickBall(kickForce);
        }
    }
    
    public void OnPass(InputValue value)
    {
        if (value.isPressed)
        {
            if (showDebugLogs) Debug.Log("🎮 OnPass called!");
            KickBall(passForce);
        }
    }
    
    public void OnAttack(InputValue value)
    {
        if (value.isPressed)
        {
            if (showDebugLogs) Debug.Log("🎮 OnAttack called! (Shooting)");
            KickBall(kickForce);
        }
    }
    
    public void OnInteract(InputValue value)
    {
        if (value.isPressed)
        {
            if (showDebugLogs) Debug.Log("🎮 OnInteract called! (Passing)");
            KickBall(passForce);
        }
    }
    
    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            if (showDebugLogs) Debug.Log("🎮 OnJump called! (Kicking)");
            KickBall(kickForce);
        }
    }
    
    public float GetStaminaPercentage()
    {
        return currentStamina / maxStamina;
    }
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, kickRange);
        
        if (ballTransform != null && IsBallInRange())
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, ballTransform.position);
        }
    }
}
