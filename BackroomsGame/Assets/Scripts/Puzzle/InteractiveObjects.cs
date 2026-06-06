using UnityEngine;

/// <summary>
/// 可拾取物品
/// </summary>
public class PickupItem : MonoBehaviour, IInteractable
{
    [Header("物品数据")]
    [SerializeField] private ItemData itemData;
    [SerializeField] private bool destroyOnPickup = true;
    
    [Header("效果")]
    [SerializeField] private ParticleSystem pickupEffect;
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioSource audioSource;
    
    [Header("旋转动画")]
    [SerializeField] private bool rotateItem = true;
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.2f;
    
    private Vector3 startPosition;
    private float bobTimer;
    
    private void Start()
    {
        startPosition = transform.position;
        
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }
    
    private void Update()
    {
        if (rotateItem)
        {
            // 旋转
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            
            // 上下浮动
            bobTimer += Time.deltaTime * bobSpeed;
            float bobOffset = Mathf.Sin(bobTimer) * bobHeight;
            transform.position = startPosition + Vector3.up * bobOffset;
        }
    }
    
    /// <summary>
    /// 玩家交互
    /// </summary>
    public void Interact(GameObject player)
    {
        Pickup(player);
    }
    
    /// <summary>
    /// 拾取物品
    /// </summary>
    private void Pickup(GameObject player)
    {
        // 播放音效
        if (pickupSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(pickupSound);
        }
        
        // 播放特效
        if (pickupEffect != null)
        {
            pickupEffect.Play();
        }
        
        // 添加到玩家物品栏
        if (GameManager.Instance != null && itemData != null)
        {
            GameManager.Instance.CollectItem(itemData);
        }
        
        // 显示UI提示
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMessage($"Picked up: {itemData.itemName}");
        }
        
        // 销毁物品
        if (destroyOnPickup)
        {
            // 延迟销毁以播放音效
            Destroy(gameObject, pickupSound != null ? pickupSound.length : 0f);
            
            // 禁用碰撞器和渲染器
            GetComponent<Collider>().enabled = false;
            GetComponent<Renderer>().enabled = false;
        }
    }
    
    /// <summary>
    /// 设置物品数据
    /// </summary>
    public void SetItemData(ItemData data)
    {
        itemData = data;
    }
    
    /// <summary>
    /// 触发器检测（自动拾取）
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 某些物品可以自动拾取
            // Pickup(other.gameObject);
        }
    }
}

/// <summary>
/// 可交互门
/// </summary>
public class InteractableDoor : MonoBehaviour, IInteractable
{
    [Header("门设置")]
    [SerializeField] private bool isLocked = true;
    [SerializeField] private ItemType requiredKeyType = ItemType.Key;
    [SerializeField] private int keysRequired = 1;
    [SerializeField] private Animator doorAnimator;
    
    [Header("音效")]
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [SerializeField] private AudioClip lockedSound;
    [SerializeField] private AudioSource audioSource;
    
    private bool isOpen = false;
    
    private void Start()
    {
        if (doorAnimator == null)
        {
            doorAnimator = GetComponent<Animator>();
        }
        
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }
    
    public void Interact(GameObject player)
    {
        if (isLocked)
        {
            TryUnlockDoor();
        }
        else
        {
            ToggleDoor();
        }
    }
    
    /// <summary>
    /// 尝试解锁门
    /// </summary>
    private void TryUnlockDoor()
    {
        if (GameManager.Instance != null)
        {
            int keyCount = GameManager.Instance.GetItemCount(requiredKeyType);
            
            if (keyCount >= keysRequired)
            {
                // 消耗钥匙
                for (int i = 0; i < keysRequired; i++)
                {
                    GameManager.Instance.UseItem(requiredKeyType);
                }
                
                // 解锁门
                isLocked = false;
                
                // 显示提示
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowMessage("Door unlocked!");
                }
                
                // 自动打开门
                ToggleDoor();
            }
            else
            {
                // 需要更多钥匙
                PlaySound(lockedSound);
                
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowMessage($"Need {keysRequired - keyCount} more key(s)");
                }
            }
        }
    }
    
    /// <summary>
    /// 切换门开关状态
    /// </summary>
    private void ToggleDoor()
    {
        isOpen = !isOpen;
        
        if (doorAnimator != null)
        {
            doorAnimator.SetBool("IsOpen", isOpen);
        }
        
        PlaySound(isOpen ? openSound : closeSound);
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
    /// 强制解锁门（用于调试）
    /// </summary>
    public void ForceUnlock()
    {
        isLocked = false;
    }
}

/// <summary>
/// 可交互开关
/// </summary>
public class InteractableSwitch : MonoBehaviour, IInteractable
{
    [Header("开关设置")]
    [SerializeField] private GameObject[] controlledObjects;
    [SerializeField] private bool isOneTimeUse = false;
    [SerializeField] private bool hasBeenUsed = false;
    
    [Header("视觉效果")]
    [SerializeField] private MeshRenderer switchRenderer;
    [SerializeField] private Material onMaterial;
    [SerializeField] private Material offMaterial;
    
    [Header("音效")]
    [SerializeField] private AudioClip switchSound;
    [SerializeField] private AudioSource audioSource;
    
    private bool isOn = false;
    
    public void Interact(GameObject player)
    {
        if (isOneTimeUse && hasBeenUsed)
        {
            return;
        }
        
        Toggle();
    }
    
    /// <summary>
    /// 切换开关状态
    /// </summary>
    private void Toggle()
    {
        isOn = !isOn;
        hasBeenUsed = true;
        
        // 更新材质
        if (switchRenderer != null)
        {
            switchRenderer.material = isOn ? onMaterial : offMaterial;
        }
        
        // 播放音效
        if (switchSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(switchSound);
        }
        
        // 控制关联对象
        foreach (GameObject obj in controlledObjects)
        {
            if (obj != null)
            {
                obj.SetActive(isOn);
            }
        }
        
        // 显示提示
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMessage(isOn ? "Switch ON" : "Switch OFF");
        }
    }
}

/// <summary>
/// 出口区域
/// </summary>
public class ExitZone : MonoBehaviour
{
    [Header("出口设置")]
    [SerializeField] private bool requiresKeys = true;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (requiresKeys && GameManager.Instance != null)
            {
                if (GameManager.Instance.HasEnoughKeys())
                {
                    GameManager.Instance.PlayerVictory();
                }
                else
                {
                    if (UIManager.Instance != null)
                    {
                        int remaining = GameManager.Instance.KeysRequired - GameManager.Instance.KeysCollected;
                        UIManager.Instance.ShowMessage($"Need {remaining} more key(s) to escape");
                    }
                }
            }
            else
            {
                GameManager.Instance?.PlayerVictory();
            }
        }
    }
}
