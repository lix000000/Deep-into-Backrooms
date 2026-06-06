using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// 理智系统
/// 管理玩家理智值，包括黑暗影响、怪物影响、幻觉效果
/// </summary>
public class SanitySystem : MonoBehaviour
{
    [Header("理智设置")]
    [SerializeField] private float maxSanity = 100f;
    [SerializeField] private float sanityRegenRate = 1f;
    [SerializeField] private float sanityRegenDelay = 5f;
    
    [Header("影响因素")]
    [SerializeField] private float darknessDrainRate = 2f;
    [SerializeField] private float enemyProximityDrain = 10f;
    [SerializeField] private float enemyProximityRange = 10f;
    [SerializeField] private LayerMask enemyLayer;
    
    [Header("幻觉效果")]
    [SerializeField] private float hallucinationThreshold = 40f;
    [SerializeField] private float severeHallucinationThreshold = 20f;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Image sanityVignette;
    [SerializeField] private Color lowSanityColor = new Color(0.5f, 0, 0, 0.3f);
    
    [Header("音效")]
    [SerializeField] private AudioClip heartBeatSound;
    [SerializeField] private AudioClip hallucinationSound;
    [SerializeField] private AudioSource audioSource;
    
    private float currentSanity;
    private float sanityRegenTimer;
    private bool isHallucinating;
    private Coroutine hallucinationCoroutine;
    
    // 属性访问器
    public float CurrentSanity => currentSanity;
    public float MaxSanity => maxSanity;
    public float SanityPercent => currentSanity / maxSanity;
    public bool IsHallucinating => isHallucinating;
    
    public delegate void SanityEvent(float sanity);
    public event SanityEvent OnSanityChanged;
    public event SanityEvent OnSanityLow;
    public event SanityEvent OnSanityCritical;
    
    private void Awake()
    {
        currentSanity = maxSanity;
        
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }
        
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }
    
    private void Update()
    {
        HandleSanityDrain();
        HandleSanityRegen();
        HandleHallucinations();
        UpdateVisualEffects();
        DetectNearbyEnemies();
    }
    
    /// <summary>
    /// 处理黑暗环境下的理智消耗
    /// </summary>
    private void HandleSanityDrain()
    {
        // 检测玩家是否在黑暗中
        bool isInDarkness = !IsPlayerInLight();
        
        if (isInDarkness)
        {
            ConsumeSanity(darknessDrainRate * Time.deltaTime);
            sanityRegenTimer = sanityRegenDelay;
        }
    }
    
    /// <summary>
    /// 检测玩家是否在光照下
    /// </summary>
    private bool IsPlayerInLight()
    {
        // 检测周围的光源
        Light[] lights = FindObjectsOfType<Light>();
        
        foreach (Light light in lights)
        {
            if (!light.enabled) continue;
            
            float distance = Vector3.Distance(transform.position, light.transform.position);
            float lightRange = light.range;
            
            if (distance < lightRange)
            {
                // 检查是否被遮挡
                Vector3 direction = (transform.position - light.transform.position).normalized;
                RaycastHit hit;
                
                if (light.type == LightType.Spot)
                {
                    float angle = Vector3.Angle(light.transform.forward, -direction);
                    if (angle < light.spotAngle / 2f)
                    {
                        if (!Physics.Raycast(light.transform.position, direction, out hit, lightRange))
                        {
                            return true;
                        }
                    }
                }
                else if (light.type == LightType.Point)
                {
                    if (!Physics.Raycast(light.transform.position, direction, out hit, lightRange))
                    {
                        return true;
                    }
                }
            }
        }
        
        return false;
    }
    
    /// <summary>
    /// 检测附近的敌人
    /// </summary>
    private void DetectNearbyEnemies()
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, enemyProximityRange, enemyLayer);
        
        foreach (Collider enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            float drain = (1 - (distance / enemyProximityRange)) * enemyProximityDrain * Time.deltaTime;
            ConsumeSanity(drain);
        }
    }
    
    /// <summary>
    /// 处理理智恢复
    /// </summary>
    private void HandleSanityRegen()
    {
        sanityRegenTimer -= Time.deltaTime;
        
        if (sanityRegenTimer <= 0 && currentSanity < maxSanity)
        {
            RestoreSanity(sanityRegenRate * Time.deltaTime);
        }
    }
    
    /// <summary>
    /// 恢复理智
    /// </summary>
    public void RestoreSanity(float amount)
    {
        float oldSanity = currentSanity;
        currentSanity = Mathf.Min(maxSanity, currentSanity + amount);
        
        if (oldSanity != currentSanity)
        {
            OnSanityChanged?.Invoke(currentSanity);
        }
    }
    
    /// <summary>
    /// 消耗理智
    /// </summary>
    public void ConsumeSanity(float amount)
    {
        float oldSanity = currentSanity;
        currentSanity = Mathf.Max(0, currentSanity - amount);
        sanityRegenTimer = sanityRegenDelay;
        
        if (oldSanity != currentSanity)
        {
            OnSanityChanged?.Invoke(currentSanity);
        }
        
        // 触发理智低事件
        if (currentSanity < severeHallucinationThreshold && oldSanity >= severeHallucinationThreshold)
        {
            OnSanityCritical?.Invoke(currentSanity);
        }
        else if (currentSanity < hallucinationThreshold && oldSanity >= hallucinationThreshold)
        {
            OnSanityLow?.Invoke(currentSanity);
        }
    }
    
    /// <summary>
    /// 处理幻觉效果
    /// </summary>
    private void HandleHallucinations()
    {
        if (currentSanity < hallucinationThreshold)
        {
            if (!isHallucinating)
            {
                StartHallucinations();
            }
            
            // 根据理智值调整幻觉强度
            float intensity = 1 - (currentSanity / hallucinationThreshold);
            UpdateHallucinationIntensity(intensity);
        }
        else if (isHallucinating)
        {
            StopHallucinations();
        }
    }
    
    /// <summary>
    /// 开始幻觉效果
    /// </summary>
    private void StartHallucinations()
    {
        isHallucinating = true;
        
        if (hallucinationCoroutine != null)
        {
            StopCoroutine(hallucinationCoroutine);
        }
        
        hallucinationCoroutine = StartCoroutine(HallucinationEffect());
    }
    
    /// <summary>
    /// 停止幻觉效果
    /// </summary>
    private void StopHallucinations()
    {
        isHallucinating = false;
        
        if (hallucinationCoroutine != null)
        {
            StopCoroutine(hallucinationCoroutine);
            hallucinationCoroutine = null;
        }
        
        // 重置相机效果
        if (playerCamera != null)
        {
            playerCamera.transform.localPosition = Vector3.zero;
        }
        
        if (sanityVignette != null)
        {
            sanityVignette.color = Color.clear;
        }
    }
    
    /// <summary>
    /// 幻觉协程效果
    /// </summary>
    private IEnumerator HallucinationEffect()
    {
        while (isHallucinating)
        {
            // 随机相机抖动
            float shakeAmount = (1 - SanityPercent) * 0.1f;
            Vector3 shake = new Vector3(
                Random.Range(-shakeAmount, shakeAmount),
                Random.Range(-shakeAmount, shakeAmount),
                0
            );
            
            if (playerCamera != null)
            {
                playerCamera.transform.localPosition = shake;
            }
            
            // 随机播放幻觉音效
            if (Random.value < 0.01f && hallucinationSound != null)
            {
                audioSource.PlayOneShot(hallucinationSound, 0.5f);
            }
            
            // 心跳音效
            if (currentSanity < severeHallucinationThreshold && heartBeatSound != null)
            {
                if (!audioSource.isPlaying)
                {
                    audioSource.PlayOneShot(heartBeatSound);
                }
            }
            
            yield return new WaitForSeconds(0.1f);
        }
    }
    
    /// <summary>
    /// 更新幻觉强度
    /// </summary>
    private void UpdateHallucinationIntensity(float intensity)
    {
        // 更新边缘效果
        if (sanityVignette != null)
        {
            Color color = lowSanityColor;
            color.a = intensity * 0.5f;
            sanityVignette.color = color;
        }
    }
    
    /// <summary>
    /// 更新视觉效果
    /// </summary>
    private void UpdateVisualEffects()
    {
        // 可以添加更多后处理效果，如色差、模糊等
    }
    
    /// <summary>
    /// 使用药物恢复理智
    /// </summary>
    public void UseMedicine(float restoreAmount)
    {
        RestoreSanity(restoreAmount);
        sanityRegenTimer = 0;
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, enemyProximityRange);
    }
}
