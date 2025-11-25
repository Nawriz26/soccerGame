using UnityEngine;
using UnityEngine.AI;

public class AIOpponent_WithTackle : MonoBehaviour
{
    [Header("AI Settings")]
    public float chaseSpeed = 6f;
    public float defendSpeed = 5f;
    public float attackSpeed = 8f;
    public float kickRange = 3f;
    public float kickForce = 12f;
    public float reactionTime = 0.3f;
    
    [Header("Attack/Tackle Settings")]
    public float tackleRange = 2f;
    public float tackleForce = 10f;
    public float tackleCooldown = 2f;
    public float attackPlayerDistance = 8f;
    
    [Header("AI Behavior")]
    public Transform defendPosition;
    public Transform opponentGoal;
    public float defendRadius = 15f;
    
    [Header("Debug")]
    public bool showDebugLogs = true;
    public bool showDebugGizmos = true;
    
    private enum AIState { Chase, Defend, Shoot, AttackPlayer }
    private AIState currentState = AIState.Defend;
    
    private NavMeshAgent agent;
    private Transform ballTransform;
    private Transform playerTransform;
    private Rigidbody playerRigidbody;
    private float nextReactionTime;
    private float stateChangeTime;
    private float lastTackleTime;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        if (agent == null)
        {
            Debug.LogError("AIOpponent: No NavMeshAgent found!");
            return;
        }
        
        agent.speed = defendSpeed;
        agent.angularSpeed = 300f;
        agent.acceleration = 12f;
        agent.stoppingDistance = 1f;
        agent.autoBraking = true;
        
        GameObject ball = GameObject.FindGameObjectWithTag("Ball");
        if (ball != null)
        {
            ballTransform = ball.transform;
            if (showDebugLogs) Debug.Log("✓ AI found ball: " + ball.name);
        }
        else
        {
            Debug.LogError("✗ AI cannot find Ball!");
        }
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerRigidbody = player.GetComponent<Rigidbody>();
            if (showDebugLogs) Debug.Log("✓ AI found player: " + player.name);
        }
        else
        {
            Debug.LogWarning("✗ AI cannot find Player!");
        }
        
        if (defendPosition == null)
        {
            GameObject defendPos = GameObject.Find("AI_DefendPosition");
            if (defendPos == null)
            {
                defendPos = new GameObject("AI_DefendPosition");
                defendPosition = defendPos.transform;
                defendPosition.position = new Vector3(0f, 0f, -20f);
                if (showDebugLogs) Debug.Log("✓ AI created defend position");
            }
            else
            {
                defendPosition = defendPos.transform;
            }
        }
        
        if (opponentGoal == null)
        {
            GameObject goal = GameObject.Find("PlayerGoal");
            if (goal != null)
            {
                opponentGoal = goal.transform;
                if (showDebugLogs) Debug.Log("✓ AI found opponent goal");
            }
        }
        
        nextReactionTime = Time.time + reactionTime;
        stateChangeTime = Time.time;
        lastTackleTime = -tackleCooldown;
        
        if (agent.isOnNavMesh)
        {
            if (showDebugLogs) Debug.Log("✓ AI is on NavMesh!");
        }
        else
        {
            Debug.LogError("✗ AI is NOT on NavMesh!");
        }
    }
    
    void Update()
    {
        if (agent == null || !agent.isOnNavMesh)
        {
            if (showDebugLogs && Time.frameCount % 60 == 0)
            {
                Debug.LogWarning("AI cannot move - not on NavMesh!");
            }
            return;
        }
        
        if (Time.time < nextReactionTime) return;
        
        UpdateAIState();
        ExecuteAIBehavior();
    }
    
    void UpdateAIState()
    {
        if (ballTransform == null || playerTransform == null) return;
        
        float distanceToBall = Vector3.Distance(transform.position, ballTransform.position);
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        float distancePlayerToBall = Vector3.Distance(playerTransform.position, ballTransform.position);
        
        AIState previousState = currentState;
        
        bool playerHasBall = distancePlayerToBall < 3f;
        bool canTackle = Time.time - lastTackleTime >= tackleCooldown;
        
        if (distanceToBall <= kickRange && !playerHasBall)
        {
            currentState = AIState.Shoot;
        }
        else if (playerHasBall && distanceToPlayer < attackPlayerDistance && canTackle)
        {
            currentState = AIState.AttackPlayer;
        }
        else if (distanceToBall < distancePlayerToBall && distanceToBall < defendRadius)
        {
            currentState = AIState.Chase;
        }
        else
        {
            currentState = AIState.Defend;
        }
        
        if (currentState != previousState)
        {
            stateChangeTime = Time.time;
            if (showDebugLogs)
            {
                Debug.Log($"🤖 AI state: {previousState} → {currentState}");
            }
        }
    }
    
    void ExecuteAIBehavior()
    {
        switch (currentState)
        {
            case AIState.Chase:
                agent.speed = chaseSpeed;
                agent.isStopped = false;
                if (ballTransform != null)
                {
                    agent.SetDestination(ballTransform.position);
                    
                    if (showDebugLogs && Time.frameCount % 120 == 0)
                    {
                        Debug.Log("🏃 AI chasing ball");
                    }
                }
                break;
                
            case AIState.Defend:
                agent.speed = defendSpeed;
                agent.isStopped = false;
                if (defendPosition != null)
                {
                    agent.SetDestination(defendPosition.position);
                    
                    if (showDebugLogs && Time.frameCount % 120 == 0)
                    {
                        Debug.Log("🛡️ AI defending");
                    }
                }
                break;
                
            case AIState.Shoot:
                agent.isStopped = true;
                ShootAtGoal();
                nextReactionTime = Time.time + reactionTime;
                break;
                
            case AIState.AttackPlayer:
                agent.speed = attackSpeed;
                agent.isStopped = false;
                AttackPlayer();
                break;
        }
    }
    
    void AttackPlayer()
    {
        if (playerTransform == null) return;
        
        agent.SetDestination(playerTransform.position);
        
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        
        if (distanceToPlayer <= tackleRange)
        {
            TacklePlayer();
        }
        
        if (showDebugLogs && Time.frameCount % 60 == 0)
        {
            Debug.Log($"⚔️ AI attacking player! Distance: {distanceToPlayer:F1}");
        }
    }
    
    void TacklePlayer()
    {
        if (Time.time - lastTackleTime < tackleCooldown) return;
        
        if (playerRigidbody != null)
        {
            Vector3 tackleDirection = (playerTransform.position - transform.position).normalized;
            playerRigidbody.AddForce(tackleDirection * tackleForce, ForceMode.Impulse);
            
            if (showDebugLogs)
            {
                Debug.Log($"💥 AI TACKLED PLAYER! Force: {tackleForce}");
            }
            
            lastTackleTime = Time.time;
            nextReactionTime = Time.time + reactionTime;
        }
    }
    
    void ShootAtGoal()
    {
        if (ballTransform == null || opponentGoal == null) return;
        
        Rigidbody ballRb = ballTransform.GetComponent<Rigidbody>();
        if (ballRb != null)
        {
            Vector3 shootDirection = (opponentGoal.position - ballTransform.position).normalized;
            ballRb.AddForce(shootDirection * kickForce, ForceMode.Impulse);
            
            if (showDebugLogs)
            {
                Debug.Log($"⚽ AI shot ball! Force: {kickForce}");
            }
        }
    }
    
    public void SetDefendPosition(Vector3 position)
    {
        if (defendPosition != null)
        {
            defendPosition.position = position;
        }
    }
    
    void OnDrawGizmos()
    {
        if (!showDebugGizmos) return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, kickRange);
        
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, tackleRange);
        
        if (defendPosition != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(defendPosition.position, 1f);
        }
        
        if (ballTransform != null && currentState == AIState.Chase)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, ballTransform.position);
        }
        
        if (playerTransform != null && currentState == AIState.AttackPlayer)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, playerTransform.position);
            Gizmos.DrawWireSphere(playerTransform.position, 0.5f);
        }
        
        if (agent != null && agent.hasPath)
        {
            Gizmos.color = Color.yellow;
            Vector3[] path = agent.path.corners;
            for (int i = 0; i < path.Length - 1; i++)
            {
                Gizmos.DrawLine(path[i], path[i + 1]);
            }
        }
    }
}
