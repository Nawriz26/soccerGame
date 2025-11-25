using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MatchManager : MonoBehaviour
{
    [Header("Match Settings")]
    public float matchDuration = 120f;
    public Vector3 kickoffPosition = Vector3.zero;
    
    [Header("References")]
    public Transform playerSpawn;
    public Transform aiSpawn;
    public BallController ball;
    
    private int playerScore = 0;
    private int aiScore = 0;
    private float currentMatchTime;
    private bool matchActive = false;
    private UIManager uiManager;
    
    void Start()
    {
        uiManager = FindFirstObjectByType<UIManager>();
        currentMatchTime = matchDuration;
        StartMatch();
    }
    
    void Update()
    {
        if (matchActive)
        {
            UpdateMatchTimer();
        }
        
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ExitGame();
        }
    }
    
    void UpdateMatchTimer()
    {
        currentMatchTime -= Time.deltaTime;
        
        if (uiManager != null)
        {
            uiManager.UpdateTimer(currentMatchTime);
        }
        
        if (currentMatchTime <= 0)
        {
            EndMatch();
        }
    }
    
    public void StartMatch()
    {
        matchActive = true;
        playerScore = 0;
        aiScore = 0;
        currentMatchTime = matchDuration;
        
        ResetPositions();
        
        if (uiManager != null)
        {
            uiManager.UpdateScore(playerScore, aiScore);
            uiManager.UpdateTimer(currentMatchTime);
        }
    }
    
    public void OnGoalScored(bool playerScored)
    {
        if (playerScored)
        {
            playerScore++;
        }
        else
        {
            aiScore++;
        }
        
        if (uiManager != null)
        {
            uiManager.UpdateScore(playerScore, aiScore);
        }
        
        Invoke(nameof(ResetForKickoff), 2f);
    }
    
    void ResetForKickoff()
    {
        ResetPositions();
    }
    
    void ResetPositions()
    {
        if (ball != null)
        {
            ball.ResetBall(kickoffPosition);
        }
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && playerSpawn != null)
        {
            player.transform.position = playerSpawn.position;
            player.transform.rotation = playerSpawn.rotation;
            
            Rigidbody playerRb = player.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                playerRb.linearVelocity = Vector3.zero;
                playerRb.angularVelocity = Vector3.zero;
            }
        }
        
        GameObject ai = GameObject.FindGameObjectWithTag("AI");
        if (ai != null && aiSpawn != null)
        {
            ai.transform.position = aiSpawn.position;
            ai.transform.rotation = aiSpawn.rotation;
            
            UnityEngine.AI.NavMeshAgent aiAgent = ai.GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (aiAgent != null)
            {
                aiAgent.Warp(aiSpawn.position);
            }
        }
    }
    
    void EndMatch()
    {
        matchActive = false;
        
        if (uiManager != null)
        {
            string result;
            if (playerScore > aiScore)
            {
                result = "You Win!";
            }
            else if (aiScore > playerScore)
            {
                result = "You Lose!";
            }
            else
            {
                result = "Draw!";
            }
            
            uiManager.ShowMatchResult(result, playerScore, aiScore);
        }
    }
    
    public void RestartMatch()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        Debug.Log("Game Exited!");
    }
    
    public int GetPlayerScore() { return playerScore; }
    public int GetAIScore() { return aiScore; }
    public float GetRemainingTime() { return currentMatchTime; }
    public bool IsMatchActive() { return matchActive; }
}
