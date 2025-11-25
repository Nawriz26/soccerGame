using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("HUD Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public Image staminaBar;
    public StaminaBarController staminaBarController;
    
    [Header("Match Result Panel")]
    public GameObject matchResultPanel;
    public TextMeshProUGUI matchResultText;
    public TextMeshProUGUI finalScoreText;
    public Button restartButton;
    
    private PlayerController_Complete player;
    private MatchManager matchManager;
    
    void Start()
    {
        player = FindFirstObjectByType<PlayerController_Complete>();
        if (player == null)
        {
            Debug.LogError("❌ UIManager could not find PlayerController_Complete!");
        }
        else
        {
            Debug.Log("✓ UIManager found player!");
        }
        
        matchManager = FindFirstObjectByType<MatchManager>();
        
        if (matchResultPanel != null)
        {
            matchResultPanel.SetActive(false);
        }
        
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }
    }
    
    void Update()
    {
        UpdateStaminaBar();
    }
    
    public void UpdateScore(int playerScore, int aiScore)
    {
        if (scoreText != null)
        {
            scoreText.text = $"{playerScore} - {aiScore}";
        }
    }
    
    public void UpdateTimer(float timeRemaining)
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }
    
    void UpdateStaminaBar()
    {
        if (player == null) return;
        
        float staminaPercent = player.GetStaminaPercentage();
        
        if (staminaBarController != null)
        {
            staminaBarController.SetFillAmount(staminaPercent);
        }
        else if (staminaBar != null)
        {
            staminaBar.fillAmount = staminaPercent;
        }
        
        if (Time.frameCount % 60 == 0)
        {
            Debug.Log($"📊 Stamina: {staminaPercent:P0}");
        }
    }
    
    public void ShowMatchResult(string result, int playerScore, int aiScore)
    {
        if (matchResultPanel != null)
        {
            matchResultPanel.SetActive(true);
        }
        
        if (matchResultText != null)
        {
            matchResultText.text = result;
        }
        
        if (finalScoreText != null)
        {
            finalScoreText.text = $"Final Score: {playerScore} - {aiScore}";
        }
    }
    
    void OnRestartClicked()
    {
        if (matchManager != null)
        {
            matchManager.RestartMatch();
        }
    }
}
