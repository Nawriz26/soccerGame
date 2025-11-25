using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public enum GoalOwner { Player, AI }
    public GoalOwner goalOwner;
    
    [Header("Goal Settings")]
    public AudioClip goalScoredSound;
    
    private MatchManager matchManager;
    private AudioSource audioSource;
    
    void Start()
    {
        matchManager = FindFirstObjectByType<MatchManager>();
        audioSource = GetComponent<AudioSource>();
        
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            if (matchManager != null)
            {
                if (goalOwner == GoalOwner.Player)
                {
                    matchManager.OnGoalScored(false);
                }
                else
                {
                    matchManager.OnGoalScored(true);
                }
            }
            
            PlayGoalSound();
        }
    }
    
    void PlayGoalSound()
    {
        if (audioSource != null && goalScoredSound != null)
        {
            audioSource.PlayOneShot(goalScoredSound);
        }
    }
}
