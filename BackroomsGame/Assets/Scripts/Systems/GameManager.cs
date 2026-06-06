using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 游戏管理器 - 单例模式
/// 管理游戏状态、关卡进度、全局事件
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("游戏设置")]
    [SerializeField] private bool isPaused = false;
    [SerializeField] private float gameTime = 0f;
    [SerializeField] private int currentLevel = 1;
    
    [Header("玩家引用")]
    [SerializeField] private GameObject player;
    [SerializeField] private FirstPersonController playerController;
    [SerializeField] private FlashlightController flashlight;
    [SerializeField] private SanitySystem sanitySystem;
    
    [Header("物品系统")]
    [SerializeField] private List<ItemData> collectedItems = new List<ItemData>();
    [SerializeField] private Dictionary<ItemType, int> inventory = new Dictionary<ItemType, int>();
    
    [Header("目标")]
    [SerializeField] private int keysRequired = 3;
    [SerializeField] private int keysCollected = 0;
    
    // 游戏状态
    private GameState currentState;
    
    // 事件
    public delegate void GameStateEvent(GameState newState);
    public event GameStateEvent OnGameStateChanged;
    
    public delegate void ItemEvent(ItemType itemType, int count);
    public event ItemEvent OnItemCollected;
    public event ItemEvent OnItemUsed;
    
    // 属性访问器
    public GameState CurrentState => currentState;
    public bool IsPaused => isPaused;
    public float GameTime => gameTime;
    public int CurrentLevel => currentLevel;
    public int KeysCollected => keysCollected;
    public int KeysRequired => keysRequired;
    
    private void Awake()
    {
        // 单例模式
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        InitializeGame();
    }
    
    private void Update()
    {
        if (currentState == GameState.Playing)
        {
            gameTime += Time.deltaTime;
        }
        
        // 按ESC暂停
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }
    
    /// <summary>
    /// 初始化游戏
    /// </summary>
    private void InitializeGame()
    {
        currentState = GameState.Menu;
        
        // 初始化物品栏
        foreach (ItemType type in System.Enum.GetValues(typeof(ItemType)))
        {
            inventory[type] = 0;
        }
        
        // 查找玩家引用
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        
        if (player != null)
        {
            playerController = player.GetComponent<FirstPersonController>();
            flashlight = player.GetComponent<FlashlightController>();
            sanitySystem = player.GetComponent<SanitySystem>();
        }
    }
    
    /// <summary>
    /// 开始新游戏
    /// </summary>
    public void StartNewGame()
    {
        currentLevel = 1;
        gameTime = 0f;
        keysCollected = 0;
        collectedItems.Clear();
        
        // 重置物品栏
        foreach (ItemType type in System.Enum.GetValues(typeof(ItemType)))
        {
            inventory[type] = 0;
        }
        
        SetGameState(GameState.Playing);
        
        Debug.Log("New game started");
    }
    
    /// <summary>
    /// 设置游戏状态
    /// </summary>
    public void SetGameState(GameState newState)
    {
        GameState oldState = currentState;
        currentState = newState;
        
        switch (newState)
        {
            case GameState.Menu:
                Time.timeScale = 0f;
                break;
                
            case GameState.Playing:
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;
                
            case GameState.Paused:
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;
                
            case GameState.GameOver:
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;
                
            case GameState.Victory:
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;
        }
        
        OnGameStateChanged?.Invoke(newState);
        
        Debug.Log($"Game state changed: {oldState} -> {newState}");
    }
    
    /// <summary>
    /// 切换暂停状态
    /// </summary>
    public void TogglePause()
    {
        if (currentState == GameState.Playing)
        {
            SetGameState(GameState.Paused);
        }
        else if (currentState == GameState.Paused)
        {
            SetGameState(GameState.Playing);
        }
    }
    
    /// <summary>
    /// 收集物品
    /// </summary>
    public void CollectItem(ItemData item)
    {
        collectedItems.Add(item);
        inventory[item.itemType]++;
        
        // 如果是钥匙，增加计数
        if (item.itemType == ItemType.Key)
        {
            keysCollected++;
            
            // 检查是否收集了足够的钥匙
            if (keysCollected >= keysRequired)
            {
                Debug.Log("All keys collected! Find the exit.");
            }
        }
        
        OnItemCollected?.Invoke(item.itemType, inventory[item.itemType]);
        
        Debug.Log($"Collected item: {item.itemName} (Total: {inventory[item.itemType]})");
    }
    
    /// <summary>
    /// 使用物品
    /// </summary>
    public bool UseItem(ItemType itemType)
    {
        if (inventory[itemType] > 0)
        {
            inventory[itemType]--;
            
            // 应用物品效果
            ApplyItemEffect(itemType);
            
            OnItemUsed?.Invoke(itemType, inventory[itemType]);
            
            Debug.Log($"Used item: {itemType} (Remaining: {inventory[itemType]})");
            return true;
        }
        
        return false;
    }
    
    /// <summary>
    /// 应用物品效果
    /// </summary>
    private void ApplyItemEffect(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.Battery:
                if (flashlight != null)
                {
                    flashlight.AddBattery(50f);
                }
                break;
                
            case ItemType.Medicine:
                if (sanitySystem != null)
                {
                    sanitySystem.UseMedicine(30f);
                }
                break;
                
            case ItemType.StaminaDrink:
                if (playerController != null)
                {
                    playerController.RestoreStamina(50f);
                }
                break;
        }
    }
    
    /// <summary>
    /// 获取物品数量
    /// </summary>
    public int GetItemCount(ItemType itemType)
    {
        return inventory[itemType];
    }
    
    /// <summary>
    /// 检查是否有足够的钥匙
    /// </summary>
    public bool HasEnoughKeys()
    {
        return keysCollected >= keysRequired;
    }
    
    /// <summary>
    /// 玩家死亡
    /// </summary>
    public void PlayerDeath()
    {
        SetGameState(GameState.GameOver);
        
        Debug.Log("Player died - Game Over");
    }
    
    /// <summary>
    /// 玩家胜利
    /// </summary>
    public void PlayerVictory()
    {
        if (HasEnoughKeys())
        {
            SetGameState(GameState.Victory);
            Debug.Log($"Victory! Time: {gameTime:F2}s");
        }
        else
        {
            Debug.Log($"Need {keysRequired - keysCollected} more keys to escape.");
        }
    }
    
    /// <summary>
    /// 加载下一关
    /// </summary>
    public void LoadNextLevel()
    {
        currentLevel++;
        keysCollected = 0;
        gameTime = 0f;
        
        // 这里可以调用场景管理器加载新场景
        // SceneManager.LoadScene($"Level_{currentLevel}");
        
        Debug.Log($"Loading level {currentLevel}");
    }
    
    /// <summary>
    /// 退出游戏
    /// </summary>
    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}

/// <summary>
/// 游戏状态枚举
/// </summary>
public enum GameState
{
    Menu,
    Playing,
    Paused,
    GameOver,
    Victory
}

/// <summary>
/// 物品类型枚举
/// </summary>
public enum ItemType
{
    Key,
    Battery,
    Medicine,
    StaminaDrink,
    Document,
    Other
}

/// <summary>
/// 物品数据结构
/// </summary>
[System.Serializable]
public class ItemData
{
    public string itemName;
    public ItemType itemType;
    public Sprite icon;
    public string description;
    public GameObject prefab;
}
