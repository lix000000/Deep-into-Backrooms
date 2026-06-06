using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 游戏UI管理器
/// 管理HUD、菜单、背包等界面元素
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    [Header("HUD元素")]
    [SerializeField] private Slider staminaBar;
    [SerializeField] private Slider sanityBar;
    [SerializeField] private Slider batteryBar;
    [SerializeField] private TextMeshProUGUI keysText;
    [SerializeField] private TextMeshProUGUI timerText;
    
    [Header("交互提示")]
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private TextMeshProUGUI interactionText;
    
    [Header("菜单面板")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private GameObject victoryMenu;
    [SerializeField] private GameObject inventoryPanel;
    
    [Header("物品栏")]
    [SerializeField] private Transform inventoryGrid;
    [SerializeField] private GameObject inventorySlotPrefab;
    
    [Header("提示信息")]
    [SerializeField] private GameObject messagePanel;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private float messageDuration = 3f;
    
    // 引用
    private FirstPersonController playerController;
    private FlashlightController flashlight;
    private SanitySystem sanitySystem;
    
    private float messageTimer;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
    }
    
    private void Start()
    {
        FindPlayerReferences();
        
        // 隐藏所有菜单
        HideAllMenus();
        
        // 订阅游戏事件
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
            GameManager.Instance.OnItemCollected += HandleItemCollected;
        }
    }
    
    private void Update()
    {
        UpdateHUD();
        HandleMessageTimer();
    }
    
    /// <summary>
    /// 查找玩家引用
    /// </summary>
    private void FindPlayerReferences()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        
        if (player != null)
        {
            playerController = player.GetComponent<FirstPersonController>();
            flashlight = player.GetComponent<FlashlightController>();
            sanitySystem = player.GetComponent<SanitySystem>();
        }
    }
    
    /// <summary>
    /// 更新HUD显示
    /// </summary>
    private void UpdateHUD()
    {
        // 更新体力条
        if (playerController != null && staminaBar != null)
        {
            staminaBar.value = playerController.StaminaPercent;
        }
        
        // 更新理智条
        if (sanitySystem != null && sanityBar != null)
        {
            sanityBar.value = sanitySystem.SanityPercent;
            
            // 低理智时改变颜色
            if (sanitySystem.SanityPercent < 0.3f)
            {
                sanityBar.fillRect.GetComponent<Image>().color = Color.red;
            }
            else if (sanitySystem.SanityPercent < 0.5f)
            {
                sanityBar.fillRect.GetComponent<Image>().color = Color.yellow;
            }
            else
            {
                sanityBar.fillRect.GetComponent<Image>().color = Color.green;
            }
        }
        
        // 更新手电筒电量
        if (flashlight != null && batteryBar != null)
        {
            batteryBar.value = flashlight.BatteryPercent;
        }
        
        // 更新钥匙计数
        if (GameManager.Instance != null && keysText != null)
        {
            keysText.text = $"Keys: {GameManager.Instance.KeysCollected}/{GameManager.Instance.KeysRequired}";
        }
        
        // 更新计时器
        if (GameManager.Instance != null && timerText != null)
        {
            float time = GameManager.Instance.GameTime;
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }
    
    /// <summary>
    /// 显示交互提示
    /// </summary>
    public void ShowInteractionPrompt(string text)
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(true);
            
            if (interactionText != null)
            {
                interactionText.text = text;
            }
        }
    }
    
    /// <summary>
    /// 隐藏交互提示
    /// </summary>
    public void HideInteractionPrompt()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
    }
    
    /// <summary>
    /// 显示消息
    /// </summary>
    public void ShowMessage(string text)
    {
        if (messagePanel != null && messageText != null)
        {
            messagePanel.SetActive(true);
            messageText.text = text;
            messageTimer = messageDuration;
        }
    }
    
    /// <summary>
    /// 处理消息计时器
    /// </summary>
    private void HandleMessageTimer()
    {
        if (messagePanel != null && messagePanel.activeSelf)
        {
            messageTimer -= Time.deltaTime;
            
            if (messageTimer <= 0)
            {
                messagePanel.SetActive(false);
            }
        }
    }
    
    /// <summary>
    /// 切换物品栏显示
    /// </summary>
    public void ToggleInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
            
            if (inventoryPanel.activeSelf)
            {
                UpdateInventoryDisplay();
            }
        }
    }
    
    /// <summary>
    /// 更新物品栏显示
    /// </summary>
    private void UpdateInventoryDisplay()
    {
        // 清除现有物品槽
        foreach (Transform child in inventoryGrid)
        {
            Destroy(child.gameObject);
        }
        
        // 创建新的物品槽
        // 这里需要根据实际物品数据创建
        // 示例代码：
        /*
        foreach (var item in inventory)
        {
            GameObject slot = Instantiate(inventorySlotPrefab, inventoryGrid);
            // 设置物品图标、名称、数量等
        }
        */
    }
    
    /// <summary>
    /// 处理游戏状态改变
    /// </summary>
    private void HandleGameStateChanged(GameState newState)
    {
        HideAllMenus();
        
        switch (newState)
        {
            case GameState.Paused:
                if (pauseMenu != null)
                {
                    pauseMenu.SetActive(true);
                }
                break;
                
            case GameState.GameOver:
                if (gameOverMenu != null)
                {
                    gameOverMenu.SetActive(true);
                }
                break;
                
            case GameState.Victory:
                if (victoryMenu != null)
                {
                    victoryMenu.SetActive(true);
                }
                break;
        }
    }
    
    /// <summary>
    /// 处理物品收集
    /// </summary>
    private void HandleItemCollected(ItemType itemType, int count)
    {
        ShowMessage($"Collected: {itemType} (x{count})");
    }
    
    /// <summary>
    /// 隐藏所有菜单
    /// </summary>
    private void HideAllMenus()
    {
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (gameOverMenu != null) gameOverMenu.SetActive(false);
        if (victoryMenu != null) victoryMenu.SetActive(false);
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
    }
    
    #region 按钮事件
    
    /// <summary>
    /// 继续游戏按钮
    /// </summary>
    public void OnResumeButton()
    {
        GameManager.Instance?.SetGameState(GameState.Playing);
    }
    
    /// <summary>
    /// 重新开始按钮
    /// </summary>
    public void OnRestartButton()
    {
        GameManager.Instance?.StartNewGame();
    }
    
    /// <summary>
    /// 返回主菜单按钮
    /// </summary>
    public void OnMainMenuButton()
    {
        GameManager.Instance?.SetGameState(GameState.Menu);
    }
    
    /// <summary>
    /// 退出游戏按钮
    /// </summary>
    public void OnQuitButton()
    {
        GameManager.Instance?.QuitGame();
    }
    
    #endregion
    
    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
            GameManager.Instance.OnItemCollected -= HandleItemCollected;
        }
    }
}
