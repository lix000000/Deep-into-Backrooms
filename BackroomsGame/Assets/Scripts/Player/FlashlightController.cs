using UnityEngine;

/// <summary>
/// 手电筒控制器
/// 管理手电筒开关、电量消耗、光照效果
/// </summary>
public class FlashlightController : MonoBehaviour
{
    [Header("手电筒设置")]
    [SerializeField] private Light flashlightLight;
    [SerializeField] private float maxBattery = 100f;
    [SerializeField] private float batteryDrainRate = 2f; // 每秒消耗
    [SerializeField] private float minIntensityToWork = 5f;
    [SerializeField] private float maxIntensity = 15f;
    
    [Header("闪烁效果")]
    [SerializeField] private bool enableFlickerAtLowBattery = true;
    [SerializeField] private float flickerThreshold = 20f;
    [SerializeField] private float flickerIntensity = 0.5f;
    
    [Header("音效")]
    [SerializeField] private AudioClip toggleSound;
    [SerializeField] private AudioClip lowBatterySound;
    [SerializeField] private AudioSource audioSource;
    
    private bool isOn = false;
    private float currentBattery;
    private bool isFlickering;
    private float flickerTimer;
    
    // 属性访问器
    public bool IsOn => isOn;
    public float CurrentBattery => currentBattery;
    public float MaxBattery => maxBattery;
    public float BatteryPercent => currentBattery / maxBattery;
    
    private void Awake()
    {
        currentBattery = maxBattery;
        
        if (flashlightLight == null)
        {
            flashlightLight = GetComponentInChildren<Light>();
        }
        
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
        
        // 初始关闭
        flashlightLight.enabled = false;
    }
    
    private void Update()
    {
        if (isOn)
        {
            // 消耗电量
            currentBattery -= batteryDrainRate * Time.deltaTime;
            currentBattery = Mathf.Max(0, currentBattery);
            
            // 电量耗尽自动关闭
            if (currentBattery <= 0)
            {
                TurnOff();
                return;
            }
            
            // 低电量闪烁
            if (enableFlickerAtLowBattery && currentBattery < flickerThreshold)
            {
                HandleFlicker();
            }
            else
            {
                isFlickering = false;
                flashlightLight.intensity = maxIntensity;
            }
            
            // 根据电量调整光照强度
            float batteryMultiplier = Mathf.Clamp01(currentBattery / 50f);
            flashlightLight.intensity = maxIntensity * batteryMultiplier;
        }
    }
    
    /// <summary>
    /// 切换手电筒开关
    /// </summary>
    public void ToggleFlashlight()
    {
        if (isOn)
        {
            TurnOff();
        }
        else
        {
            TurnOn();
        }
    }
    
    /// <summary>
    /// 打开手电筒
    /// </summary>
    public void TurnOn()
    {
        if (currentBattery > 0)
        {
            isOn = true;
            flashlightLight.enabled = true;
            PlaySound(toggleSound);
        }
    }
    
    /// <summary>
    /// 关闭手电筒
    /// </summary>
    public void TurnOff()
    {
        isOn = false;
        flashlightLight.enabled = false;
        isFlickering = false;
        PlaySound(toggleSound);
    }
    
    /// <summary>
    /// 添加电池
    /// </summary>
    public void AddBattery(float amount)
    {
        currentBattery = Mathf.Min(maxBattery, currentBattery + amount);
        
        // 如果电量恢复，停止闪烁
        if (currentBattery >= flickerThreshold)
        {
            isFlickering = false;
        }
    }
    
    /// <summary>
    /// 处理低电量闪烁效果
    /// </summary>
    private void HandleFlicker()
    {
        flickerTimer += Time.deltaTime;
        
        if (flickerTimer > Random.Range(0.05f, 0.2f))
        {
            isFlickering = !isFlickering;
            flashlightLight.intensity = isFlickering ? flickerIntensity : maxIntensity * (currentBattery / maxBattery);
            flickerTimer = 0;
            
            // 播放低电量警告音效
            if (isFlickering && Random.value < 0.3f)
            {
                PlaySound(lowBatterySound);
            }
        }
    }
    
    /// <summary>
    /// 播放音效
    /// </summary>
    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
    
    /// <summary>
    /// 设置手电筒光照颜色（用于特殊效果）
    /// </summary>
    public void SetLightColor(Color color)
    {
        if (flashlightLight != null)
        {
            flashlightLight.color = color;
        }
    }
    
    /// <summary>
    /// 重置手电筒光照颜色
    /// </summary>
    public void ResetLightColor()
    {
        if (flashlightLight != null)
        {
            flashlightLight.color = Color.white;
        }
    }
}
