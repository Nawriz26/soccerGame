using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip kickSound;
    public AudioClip goalSound;
    public AudioClip whistleSound;
    public AudioClip crowdAmbience;
    public AudioClip crowdCheer;
    
    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource musicSource;
    public AudioSource crowdSource;
    
    [Header("Volume Settings")]
    [Range(0f, 1f)] public float sfxVolume = 0.7f;
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float crowdVolume = 0.4f;
    
    private static AudioManager instance;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        SetupAudioSources();
        PlayCrowdAmbience();
    }
    
    void SetupAudioSources()
    {
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }
        sfxSource.volume = sfxVolume;
        sfxSource.playOnAwake = false;
        
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }
        musicSource.volume = musicVolume;
        musicSource.loop = true;
        
        if (crowdSource == null)
        {
            crowdSource = gameObject.AddComponent<AudioSource>();
        }
        crowdSource.volume = crowdVolume;
        crowdSource.loop = true;
    }
    
    public void PlayKickSound()
    {
        if (kickSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(kickSound);
        }
    }
    
    public void PlayGoalSound()
    {
        if (goalSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(goalSound);
        }
    }
    
    public void PlayWhistleSound()
    {
        if (whistleSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(whistleSound);
        }
    }
    
    public void PlayCrowdCheer()
    {
        if (crowdCheer != null && crowdSource != null)
        {
            crowdSource.PlayOneShot(crowdCheer);
        }
    }
    
    void PlayCrowdAmbience()
    {
        if (crowdAmbience != null && crowdSource != null && !crowdSource.isPlaying)
        {
            crowdSource.clip = crowdAmbience;
            crowdSource.Play();
        }
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null) sfxSource.volume = sfxVolume;
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null) musicSource.volume = musicVolume;
    }
    
    public void SetCrowdVolume(float volume)
    {
        crowdVolume = Mathf.Clamp01(volume);
        if (crowdSource != null) crowdSource.volume = crowdVolume;
    }
}
