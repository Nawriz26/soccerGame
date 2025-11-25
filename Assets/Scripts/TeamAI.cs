using UnityEngine;
using UnityEngine.AI;

public class TeamAI : MonoBehaviour
{
    [Header("Position")]
    public Vector3 homePosition;
    public string positionName;
    public bool isPlayerTeam;
    
    [Header("AI Settings")]
    public float chaseRange = 15f;
    public float passRange = 20f;
    public float shootRange = 25f;
    public float kickForce = 15f;
    public float passForce = 12f;
    
    [Header("Behavior")]
    public float decisionInterval = 0.5f;
    
    private NavMeshAgent agent;
    private Transform ballTransform;
    private GameObject ballObject;
    private BallController ballController;
    private Rigidbody rb;
    private float nextDecisionTime;
    private Vector3 targetGoalPosition;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        
        GameObject ball = GameObject.FindGameObjectWithTag("Ball");
        if (ball != null)
        {
            ballTransform = ball.transform;
            ballObject = ball;
            ballController = ball.GetComponent<BallController>();
        }
        
        GameObject targetGoal = GameObject.Find(isPlayerTeam ? "AIGoal" : "PlayerGoal");
        if (targetGoal != null)
        {
            targetGoalPosition = targetGoal.transform.position;
        }
        
        if (agent != null)
        {
            agent.updateRotation = true;
            agent.updatePosition = true;
        }
    }
    
    void Update()
    {
        if (ballTransform == null || agent == null) return;
        
        if (Time.time >= nextDecisionTime)
        {
            MakeDecision();
            nextDecisionTime = Time.time + decisionInterval;
        }
    }
    
    void MakeDecision()
    {
        float distanceToBall = Vector3.Distance(transform.position, ballTransform.position);
        bool hasBall = distanceToBall < 2f;
        
        if (positionName.Contains("Goalkeeper"))
        {
            GoalkeeperBehavior(distanceToBall, hasBall);
        }
        else if (positionName.Contains("Back"))
        {
            DefenderBehavior(distanceToBall, hasBall);
        }
        else if (positionName.Contains("Midfielder"))
        {
            MidfielderBehavior(distanceToBall, hasBall);
        }
        else if (positionName.Contains("Striker"))
        {
            StrikerBehavior(distanceToBall, hasBall);
        }
    }
    
    void GoalkeeperBehavior(float distanceToBall, bool hasBall)
    {
        float defensiveZone = isPlayerTeam ? -40f : 40f;
        
        if (ballTransform.position.z * (isPlayerTeam ? 1f : -1f) > defensiveZone)
        {
            Vector3 guardPosition = new Vector3(ballTransform.position.x * 0.3f, 0, homePosition.z);
            guardPosition.x = Mathf.Clamp(guardPosition.x, -8f, 8f);
            agent.SetDestination(guardPosition);
        }
        else
        {
            agent.SetDestination(homePosition);
        }
        
        if (hasBall)
        {
            KickBall(targetGoalPosition, passForce);
        }
    }
    
    void DefenderBehavior(float distanceToBall, bool hasBall)
    {
        if (hasBall)
        {
            GameObject teammate = FindNearestTeammate();
            if (teammate != null)
            {
                KickBall(teammate.transform.position, passForce);
            }
            else
            {
                agent.SetDestination(targetGoalPosition);
            }
        }
        else if (distanceToBall < chaseRange)
        {
            agent.SetDestination(ballTransform.position);
        }
        else
        {
            float returnSpeed = Mathf.Lerp(1f, 0.3f, Vector3.Distance(transform.position, homePosition) / 20f);
            Vector3 targetPos = Vector3.Lerp(homePosition, ballTransform.position, 0.2f);
            agent.SetDestination(targetPos);
        }
    }
    
    void MidfielderBehavior(float distanceToBall, bool hasBall)
    {
        if (hasBall)
        {
            float distanceToGoal = Vector3.Distance(transform.position, targetGoalPosition);
            
            if (distanceToGoal < shootRange)
            {
                KickBall(targetGoalPosition, kickForce);
            }
            else
            {
                GameObject teammate = FindForwardTeammate();
                if (teammate != null && Vector3.Distance(transform.position, teammate.transform.position) < passRange)
                {
                    KickBall(teammate.transform.position, passForce);
                }
                else
                {
                    agent.SetDestination(targetGoalPosition);
                }
            }
        }
        else if (distanceToBall < chaseRange * 1.2f)
        {
            agent.SetDestination(ballTransform.position);
        }
        else
        {
            Vector3 supportPosition = Vector3.Lerp(homePosition, ballTransform.position, 0.4f);
            agent.SetDestination(supportPosition);
        }
    }
    
    void StrikerBehavior(float distanceToBall, bool hasBall)
    {
        if (hasBall)
        {
            float distanceToGoal = Vector3.Distance(transform.position, targetGoalPosition);
            
            if (distanceToGoal < shootRange)
            {
                KickBall(targetGoalPosition, kickForce * 1.2f);
            }
            else
            {
                agent.SetDestination(targetGoalPosition);
            }
        }
        else if (distanceToBall < chaseRange * 1.5f)
        {
            agent.SetDestination(ballTransform.position);
        }
        else
        {
            Vector3 attackPosition = Vector3.Lerp(homePosition, ballTransform.position, 0.6f);
            agent.SetDestination(attackPosition);
        }
    }
    
    void KickBall(Vector3 targetPosition, float force)
    {
        if (ballObject == null) return;
        
        Vector3 direction = (targetPosition - ballTransform.position).normalized;
        direction.y = 0.2f;
        
        Rigidbody ballRb = ballObject.GetComponent<Rigidbody>();
        if (ballRb != null)
        {
            ballRb.linearVelocity = Vector3.zero;
            ballRb.AddForce(direction * force, ForceMode.VelocityChange);
        }
    }
    
    GameObject FindNearestTeammate()
    {
        GameObject[] teammates = GameObject.FindGameObjectsWithTag(isPlayerTeam ? "PlayerTeam" : "AI");
        GameObject nearest = null;
        float minDistance = float.MaxValue;
        
        foreach (GameObject teammate in teammates)
        {
            if (teammate == this.gameObject) continue;
            
            float distance = Vector3.Distance(transform.position, teammate.transform.position);
            if (distance < minDistance && distance < passRange)
            {
                minDistance = distance;
                nearest = teammate;
            }
        }
        
        return nearest;
    }
    
    GameObject FindForwardTeammate()
    {
        GameObject[] teammates = GameObject.FindGameObjectsWithTag(isPlayerTeam ? "PlayerTeam" : "AI");
        GameObject bestForward = null;
        float bestScore = float.MinValue;
        
        foreach (GameObject teammate in teammates)
        {
            if (teammate == this.gameObject) continue;
            
            float forwardness = (teammate.transform.position.z - transform.position.z) * (isPlayerTeam ? 1f : -1f);
            float distance = Vector3.Distance(transform.position, teammate.transform.position);
            
            if (forwardness > 0 && distance < passRange)
            {
                float score = forwardness - distance * 0.5f;
                if (score > bestScore)
                {
                    bestScore = score;
                    bestForward = teammate;
                }
            }
        }
        
        return bestForward;
    }
}
