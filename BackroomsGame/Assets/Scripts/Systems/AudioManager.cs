using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 音效管理器
/// 管理背景音乐、环境音效、3D空间音效
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("音频源")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource ambientSource;
    [SerializeField] private AudioSource sfxSource;
    
    [Header("音效库")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip gameplayMusic;
    [SerializeField] private AudioClip[] ambientSounds;
    [SerializeField] private AudioClip footstepSound;
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip doorCloseSound;
    [SerializeField] private AudioClip enemyNearbySound;
    
    [Header("音量设置")]
    [SerializeField] private float masterVolume = 1f;
    [SerializeField] private float musicVolume = 0.5f;
    [SerializeField] private float sfxVolume = 0.8f;
    [SerializeField] private float ambientVolume = 0.6f;
    
    [Header("环境音设置")]
    [SerializeField] private float ambientInterval = 10f;
    [SerializeField] private float ambientRandomness = 5f;
    
    // 音效池
    private List<AudioSource> audioPool = new List<AudioSource>();
    private int poolSize = 10;
    
    private float ambientTimer;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        InitializeAudioPool();
    }
    
    private void Start()
    {
        PlayMainMenuMusic();
    }
    
    private void Update()
    {
        HandleAmbientSound();
    }
    
    /// <summary>
    /// 初始化音频池
    /// </summary>
    private void InitializeAudioPool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject audioObj = new GameObject($"AudioSource_{i}");
            audioObj.transform.parent = transform;
            AudioSource source = audioObj.AddComponent<AudioSource>();
            source.playOnAwake = false;
            audioPool.Add(source);
        }
    }
    
    /// <summary>
    /// 获取可用的音频源
    /// </summary>
    private AudioSource GetAvailableAudioSource()
    {
        foreach (AudioSource source in audioPool)
        {
            if (!source.isPlaying)
            {
                return source;
            }
        }
        
        // 如果池满了，创建新的
        GameObject audioObj = new GameObject($"AudioSource_{audioPool.Count}");
        audioObj.transform.parent = transform;
        AudioSource newSource = audioObj.AddComponent<AudioSource>();
        newSource.playOnAwake = false;
        audioPool.Add(newSource);
        
        return newSource;
    }
    
    /// <summary>
    /// 处理环境音
    /// </summary>
    private void HandleAmbientSound()
    {
        if (ambientSounds == null || ambientSounds.Length == 0) return;
        
        ambientTimer -= Time.deltaTime;
        
        if (ambientTimer <= 0)
        {
            PlayRandomAmbientSound();
            ambientTimer = ambientInterval + Random.Range(-ambientRandomness, ambientRandomness);
        }
    }
    
    /// <summary>
    /// 播放随机环境音
    /// </summary>
    private void PlayRandomAmbientSound()
    {
        if (ambientSource != null && ambientSounds.Length > 0)
        {
            AudioClip clip = ambientSounds[Random.Range(0, ambientSounds.Length)];
            ambientSource.PlayOneShot(clip, ambientVolume * masterVolume);
        }
    }
    
    #region 音乐控制
    
    /// <summary>
    /// 播放主菜单音乐
    /// </summary>
    public void PlayMainMenuMusic()
    {
        if (musicSource != null && mainMenuMusic != null)
        {
            musicSource.clip = mainMenuMusic;
            musicSource.volume = musicVolume * masterVolume;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
    
    /// <summary>
    /// 播放游戏音乐
    /// </summary>
    public void PlayGameplayMusic()
    {
        if (musicSource != null && gameplayMusic != null)
        {
            musicSource.clip = gameplayMusic;
            musicSource.volume = musicVolume * masterVolume;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
    
    /// <summary>
    /// 停止音乐
    /// </summary>
    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }
    
    /// <summary>
    /// 淡入音乐
    /// </summary>
    public void FadeInMusic(float duration = 1f)
    {
        StartCoroutine(FadeMusic(musicVolume * masterVolume, duration));
    }
    
    /// <summary>
    /// 淡出音乐
    /// </summary>
    public void FadeOutMusic(float duration = 1f)
    {
        StartCoroutine(FadeMusic(0f, duration));
    }
    
    private System.Collections.IEnumerator FadeMusic(float targetVolume, float duration)
    {
        if (musicSource == null) yield break;
        
        float startVolume = musicSource.volume;
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsedTime / duration);
            yield return null;
        }
        
        musicSource.volume = targetVolume;
    }
    
    #endregion
    
    #region 音效播放
    
    /// <summary>
    /// 播放音效
    /// </summary>
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volumeScale * sfxVolume * masterVolume);
        }
    }
    
    /// <summary>
    /// 播放3D空间音效
    /// </summary>
    public void Play3DSFX(AudioClip clip, Vector3 position, float volumeScale = 1f, float maxDistance = 20f)
    {
        if (clip == null) return;
        
        AudioSource source = GetAvailableAudioSource();
        
        source.transform.position = position;
        source.clip = clip;
        source.volume = volumeScale * sfxVolume * masterVolume;
        source.spatialBlend = 1f;
        source.maxDistance = maxDistance;
        source.minDistance = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.Play();
    }
    
    /// <summary>
    /// 播放脚步声
    /// </summary>
    public void PlayFootstep()
    {
        PlaySFX(footstepSound, 0.5f);
    }
    
    /// <summary>
    /// 播放拾取音效
    /// </summary>
    public void PlayPickup()
    {
        PlaySFX(pickupSound);
    }
    
    /// <summary>
    /// 播放门开关音效
    /// </summary>
    public void PlayDoorSound(bool isOpen)
    {
        PlaySFX(isOpen ? doorOpenSound : doorCloseSound);
    }
    
    /// <summary>
    /// 播放敌人接近警告音效
    /// </summary>
    public void PlayEnemyNearbyWarning()
    {
        PlaySFX(enemyNearbySound, 0.7f);
    }
    
    #endregion
    
    #region 音量控制
    
    /// <summary>
    /// 设置主音量
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
    }
    
    /// <summary>
    /// 设置音乐音量
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
        {
            musicSource.volume = musicVolume * masterVolume;
        }
    }
    
    /// <summary>
    /// 设置音效音量
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
    }
    
    /// <summary>
    /// 设置环境音音量
    /// </summary>
    public void SetAmbientVolume(float volume)
    {
        ambientVolume = Mathf.Clamp01(volume);
        if (ambientSource != null)
        {
            ambientSource.volume = ambientVolume * masterVolume;
        }
    }
    
    /// <summary>
    /// 更新所有音量
    /// </summary>
    private void UpdateAllVolumes()
    {
        if (musicSource != null)
        {
            musicSource.volume = musicVolume * masterVolume;
        }
        
        if (ambientSource != null)
        {
            ambientSource.volume = ambientVolume * masterVolume;
        }
    }
    
    #endregion
}
