# 后室探索游戏 - 开发者指南

## 目录

1. [项目概述](#项目概述)
2. [快速开始](#快速开始)
3. [系统架构](#系统架构)
4. [核心系统详解](#核心系统详解)
5. [创建内容](#创建内容)
6. [优化指南](#优化指南)
7. [调试技巧](#调试技巧)
8. [扩展开发](#扩展开发)

---

## 项目概述

### 设计理念

本项目旨在创建一个经典的后室（Backrooms）风格的恐怖探索游戏，融合以下核心体验：

- **无限迷宫**：程序化生成的迷宫，每次游戏都是独特的体验
- **生存恐怖**：资源管理和敌人AI营造紧张氛围
- **探索发现**：收集物品、解开谜题、寻找出口
- **心理压力**：理智系统、幻觉效果增强沉浸感

### 技术选型

- **引擎**：Unity 2021.3 LTS（支持长期维护）
- **渲染管线**：Universal Render Pipeline (URP)
- **输入系统**：New Input System
- **导航系统**：NavMesh
- **脚本语言**：C#

---

## 快速开始

### 环境要求

- Unity Hub 3.0+
- Unity 2021.3 LTS 或更高版本
- Visual Studio 2019+ 或 JetBrains Rider
- Git（用于版本控制）

### 项目设置步骤

1. **克隆/下载项目**
   ```bash
   git clone <repository-url>
   cd BackroomsGame
   ```

2. **打开项目**
   - 启动 Unity Hub
   - 点击 "Open" 或 "Add"
   - 选择 `BackroomsGame` 文件夹
   - 等待 Unity 导入资源（首次可能需要几分钟）

3. **配置项目设置**
   - 打开 `Edit > Project Settings`
   - 确认以下设置：
     - **Player Settings**:
       - Company Name: BackroomsStudio
       - Product Name: Backrooms Explorer
       - API Compatibility Level: .NET Standard 2.1
     - **Physics**: 配置碰撞层
     - **Tags and Layers**: 确保已有 Player, Enemy, Interactable 等标签

4. **创建场景**
   - 右键 `Assets/Scenes` 文件夹
   - Create > Scene
   - 命名为 `MainMenu`
   - 重复创建 `Gameplay` 场景

5. **测试运行**
   - 打开 `Assets/Scenes/Gameplay` 场景
   - 点击 Play 按钮
   - 使用 WASD 移动，鼠标控制视角

### 基础场景配置

#### 创建玩家

1. 创建空物体，命名为 "Player"
2. 添加组件：
   - `CharacterController`
   - `FirstPersonController`
   - `FlashlightController`
   - `SanitySystem`
   - `AudioListener`
3. 创建子物体：
   - Camera（主摄像机）
   - Light（手电筒光源，类型为 Spot）
   - GroundCheck（地面检测点）

#### 创建迷宫生成器

1. 创建空物体，命名为 "MazeGenerator"
2. 添加 `MazeGenerator` 组件
3. 配置参数：
   - Maze Width: 20
   - Maze Height: 20
   - Cell Size: 4

#### 创建游戏管理器

1. 创建空物体，命名为 "GameManager"
2. 添加 `GameManager` 组件
3. 配置引用：
   - Player: 拖入玩家物体
   - Keys Required: 3

---

## 系统架构

### 整体架构图

```
GameManager (全局状态管理)
    ├── UIManager (界面管理)
    ├── AudioManager (音效管理)
    └── MazeGenerator (关卡生成)
    
Player (玩家系统)
    ├── FirstPersonController (移动控制)
    ├── FlashlightController (手电筒)
    └── SanitySystem (理智系统)

Enemy (敌人系统)
    ├── EntityBase (基类)
    ├── StalkerEntity (追踪者)
    ├── WandererEntity (徘徊者)
    └── AmbusherEntity (埋伏者)

Puzzle (解谜系统)
    ├── PickupItem (可拾取物品)
    ├── InteractableDoor (可交互门)
    └── InteractableSwitch (开关)
```

### 核心组件关系

```
GameManager
    ↓ (引用)
FirstPersonController ←→ FlashlightController
    ↓                      ↓
SanitySystem          (消耗电量)
    ↓
(影响视觉效果)
```

---

## 核心系统详解

### 1. 玩家控制系统

#### FirstPersonController

**职责**：处理玩家移动、视角、奔跑、蹲伏

**关键参数**：
- `walkSpeed`: 行走速度（默认 3.0）
- `runSpeed`: 奔跑速度（默认 6.0）
- `mouseSensitivity`: 鼠标灵敏度（默认 100）
- `maxStamina`: 最大体力值（默认 100）

**核心方法**：
```csharp
// 恢复体力
public void RestoreStamina(float amount)

// 消耗体力
public bool ConsumeStamina(float amount)

// 输入回调
public void OnMove(InputAction.CallbackContext context)
public void OnLook(InputAction.CallbackContext context)
public void OnRun(InputAction.CallbackContext context)
```

**扩展点**：
- 添加冲刺冲刺效果
- 实现攀爬系统
- 添加背包快捷键

#### FlashlightController

**职责**：管理手电筒开关、电量、光照效果

**关键参数**：
- `maxBattery`: 最大电量（默认 100）
- `batteryDrainRate`: 电量消耗速率（默认 2/秒）
- `flickerThreshold`: 闪烁阈值（默认 20）

**核心方法**：
```csharp
// 切换手电筒
public void ToggleFlashlight()

// 添加电池
public void AddBattery(float amount)

// 设置光照颜色
public void SetLightColor(Color color)
```

**扩展点**：
- 添加不同类型的手电筒
- 实现电池物品拾取
- 添加手电筒光束特效

#### SanitySystem

**职责**：管理理智值、处理幻觉效果

**关键参数**：
- `maxSanity`: 最大理智值（默认 100）
- `darknessDrainRate`: 黑暗消耗速率（默认 2/秒）
- `hallucinationThreshold`: 幻觉阈值（默认 40）

**核心方法**：
```csharp
// 恢复理智
public void RestoreSanity(float amount)

// 消耗理智
public void ConsumeSanity(float amount)

// 使用药物
public void UseMedicine(float restoreAmount)
```

**事件系统**：
```csharp
OnSanityChanged // 理智值改变时触发
OnSanityLow     // 理智值低于阈值时触发
OnSanityCritical // 理智值危险时触发
```

**扩展点**：
- 添加更多幻觉效果（视觉扭曲、声音幻觉）
- 实现理智值影响的游戏机制
- 添加恢复理智的道具

### 2. 迷宫生成系统

#### MazeGenerator

**职责**：程序化生成迷宫

**算法**：递归回溯算法（Recursive Backtracking）

**关键参数**：
- `mazeWidth`: 迷宫宽度（单元格数）
- `mazeHeight`: 迷宫高度（单元格数）
- `cellSize`: 单元格大小（世界单位）
- `decorationDensity`: 装饰密度（0-1）

**核心方法**：
```csharp
// 生成迷宫
[ContextMenu("Generate Maze")]
public void GenerateMaze()

// 清除迷宫
[ContextMenu("Clear Maze")]
public void ClearMaze()

// 获取单元格世界坐标
public Vector3 GetCellWorldPosition(int x, int y)

// 检查是否有墙
public bool HasWall(int x, int y, int direction)
```

**扩展点**：
- 实现不同类型的迷宫算法（Prim算法、Kruskal算法）
- 添加房间生成
- 实现多层次迷宫
- 添加迷宫主题变体

### 3. 敌人AI系统

#### EntityBase (基类)

**职责**：提供所有敌人的基础框架

**状态机**：
```
Idle (空闲)
    ↓
Wandering (巡逻/游荡)
    ↓ (检测到玩家)
Chasing (追踪)
    ↓ (进入攻击范围)
Attacking (攻击)
    ↓ (失去玩家)
Searching (搜索)
    ↓
Wandering (返回巡逻)
```

**核心方法**：
```csharp
// 状态更新（子类实现）
protected abstract void UpdateState()

// 受到伤害
public virtual void TakeDamage(float damage)

// 死亡
protected virtual void Die()
```

**扩展点**：
- 添加新状态
- 实现状态转换动画
- 添加特殊能力

#### StalkerEntity (追踪者)

**特点**：
- 持续追踪玩家
- 速度较快
- 记忆玩家最后位置
- 有巡逻路径

**配置建议**：
- Move Speed: 5
- Detection Range: 15
- Chase Speed: 7

#### WandererEntity (徘徊者)

**特点**：
- 随机游荡
- 移动缓慢
- 被动攻击
- 不会主动追踪远处玩家

**配置建议**：
- Wander Speed: 1.5
- Detection Range: 8
- Wander Radius: 10

#### AmbusherEntity (埋伏者)

**特点**：
- 躲在暗处等待
- 突然袭击
- 攻击后撤退
- 重新寻找埋伏点

**配置建议**：
- Ambush Range: 3
- Attack Speed: 8
- Ambush Wait Time: 30

### 4. 游戏管理系统

#### GameManager

**职责**：管理游戏全局状态、物品系统、胜利/失败条件

**游戏状态**：
```csharp
public enum GameState
{
    Menu,      // 主菜单
    Playing,   // 游戏中
    Paused,    // 暂停
    GameOver,  // 游戏结束
    Victory    // 胜利
}
```

**核心方法**：
```csharp
// 开始新游戏
public void StartNewGame()

// 改变游戏状态
public void SetGameState(GameState newState)

// 切换暂停
public void TogglePause()

// 收集物品
public void CollectItem(ItemData item)

// 使用物品
public bool UseItem(ItemType itemType)

// 玩家死亡
public void PlayerDeath()

// 玩家胜利
public void PlayerVictory()
```

**扩展点**：
- 添加存档系统
- 实现多关卡
- 添加成就系统
- 实现统计数据

### 5. UI系统

#### UIManager

**职责**：管理所有界面元素

**HUD元素**：
- 体力条
- 理智条
- 手电筒电量条
- 钥匙计数
- 计时器

**菜单系统**：
- 暂停菜单
- 游戏结束菜单
- 胜利菜单
- 物品栏

**核心方法**：
```csharp
// 显示交互提示
public void ShowInteractionPrompt(string text)

// 显示消息
public void ShowMessage(string text)

// 切换物品栏
public void ToggleInventory()
```

### 6. 音效系统

#### AudioManager

**职责**：管理所有音效和音乐

**音频类型**：
- 背景音乐（BGM）
- 环境音效
- 音效（SFX）
- 3D空间音效

**核心方法**：
```csharp
// 播放音乐
public void PlayGameplayMusic()

// 播放音效
public void PlaySFX(AudioClip clip, float volumeScale = 1f)

// 播放3D音效
public void Play3DSFX(AudioClip clip, Vector3 position, float volumeScale = 1f)

// 音量控制
public void SetMasterVolume(float volume)
```

---

## 创建内容

### 创建新敌人

1. **创建预制体**
   ```
   Assets/Prefabs/Enemies/NewEnemy.prefab
   ```

2. **添加组件**
   - `NavMeshAgent`
   - `AudioSource`
   - 继承自 `EntityBase` 的新脚本

3. **配置参数**
   ```csharp
   public class NewEnemy : EntityBase
   {
       protected override void UpdateState()
       {
           // 实现状态逻辑
       }
   }
   ```

4. **添加动画**
   - 创建动画控制器
   - 添加动画状态
   - 在代码中触发动画

### 创建新物品

1. **创建物品数据**
   ```csharp
   [CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
   public class ItemData : ScriptableObject
   {
       public string itemName;
       public ItemType itemType;
       public Sprite icon;
       public string description;
   }
   ```

2. **创建物品预制体**
   - 添加 `MeshRenderer` 或 `SpriteRenderer`
   - 添加 `Collider`（设置为 Trigger）
   - 添加 `PickupItem` 组件
   - 配置物品数据

3. **添加物品效果**
   ```csharp
   // 在 GameManager 中添加
   private void ApplyItemEffect(ItemType itemType)
   {
       switch (itemType)
       {
           case ItemType.NewItem:
               // 实现物品效果
               break;
       }
   }
   ```

### 创建新谜题

1. **定义谜题接口**
   ```csharp
   public interface IPuzzle
   {
       void Initialize();
       bool CheckSolution();
       void OnPuzzleSolved();
   }
   ```

2. **创建谜题脚本**
   ```csharp
   public class NewPuzzle : MonoBehaviour, IPuzzle
   {
       public void Initialize()
       {
           // 初始化谜题
       }
       
       public bool CheckSolution()
       {
           // 检查解决方案
           return false;
       }
       
       public void OnPuzzleSolved()
       {
           // 谜题解决后的效果
       }
   }
   ```

### 创建新关卡

1. **创建场景**
   - 右键 `Assets/Scenes`
   - Create > Scene
   - 命名场景

2. **配置场景**
   - 添加 `GameManager`
   - 添加 `MazeGenerator`
   - 添加 `UIManager`
   - 添加光源
   - 烘焙 NavMesh

3. **添加内容**
   - 放置敌人
   - 放置物品
   - 放置谜题元素
   - 设置起点和终点

---

## 优化指南

### 性能优化

#### 1. 渲染优化

- **使用 LOD (Level of Detail)**
  ```
  为远处的物体使用低多边形模型
  ```

- **遮挡剔除 (Occlusion Culling)**
  ```
  Window > Rendering > Occlusion Culling
  烘焙遮挡数据
  ```

- **批处理**
  ```
  使用 Static Batching 标记静态物体
  使用 GPU Instancing 渲染相同物体
  ```

#### 2. 迷宫生成优化

- **分块生成**
  ```csharp
  // 不要一次性生成整个迷宫
  // 使用分块加载
  ```

- **对象池**
  ```csharp
  // 重用墙壁和地板物体
  // 减少 Instantiate 和 Destroy 调用
  ```

#### 3. AI 优化

- **AI 更新频率**
  ```csharp
  // 使用协程降低更新频率
  IEnumerator UpdateAI()
  {
      while (true)
      {
          yield return new WaitForSeconds(0.2f);
          // AI 逻辑
      }
  }
  ```

- **距离检测优化**
  ```csharp
  // 使用平方距离避免开方运算
  if ((enemy.position - player.position).sqrMagnitude < detectionRange * detectionRange)
  {
      // 在检测范围内
  }
  ```

### 内存优化

- **资源卸载**
  ```csharp
  // 场景切换时卸载未使用资源
  Resources.UnloadUnusedAssets();
  ```

- **纹理压缩**
  ```
  使用 ASTC 或 ETC2 压缩格式
  ```

- **音频压缩**
  ```
  背景音乐使用 Vorbis 压缩
  音效使用 ADPCM 压缩
  ```

---

## 调试技巧

### 常用调试工具

#### 1. Gizmos 可视化

```csharp
private void OnDrawGizmosSelected()
{
    // 绘制检测范围
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireSphere(transform.position, detectionRange);
    
    // 绘制视线
    Gizmos.color = Color.blue;
    Gizmos.DrawRay(eyesTransform.position, transform.forward * detectionRange);
}
```

#### 2. 调试日志

```csharp
// 使用条件编译
#if UNITY_EDITOR
Debug.Log($"Enemy state: {currentState}");
#endif

// 使用 Debug.Assert
Debug.Assert(player != null, "Player reference is null!");
```

#### 3. Inspector 调试

```csharp
// 在 Inspector 中显示私有变量
[SerializeField, Tooltip("Current enemy state")]
private EntityState currentState;
```

### 常见问题排查

#### 问题1：玩家穿过墙壁

**原因**：CharacterController 碰撞设置错误

**解决方案**：
1. 检查 CharacterController 的 center 和 radius
2. 确保墙壁有 Collider
3. 检查碰撞矩阵设置

#### 问题2：敌人不移动

**原因**：NavMesh 未烘焙或参数错误

**解决方案**：
1. 打开 Window > AI > Navigation
2. 烘焙 NavMesh
3. 检查 NavMeshAgent 参数

#### 问题3：手电筒不显示

**原因**：Light 组件未正确配置

**解决方案**：
1. 检查 Light 组件的 type (应为 Spot)
2. 检查 Cookie 和 Culling Mask
3. 确认 FlashlightController 引用正确

---

## 扩展开发

### 添加新功能模块

#### 1. 存档系统

```csharp
[System.Serializable]
public class SaveData
{
    public float playerHealth;
    public Vector3 playerPosition;
    public int keysCollected;
    public float gameTime;
}

public class SaveSystem : MonoBehaviour
{
    public void SaveGame()
    {
        SaveData data = new SaveData();
        // 填充数据
        
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("SaveData", json);
        PlayerPrefs.Save();
    }
    
    public SaveData LoadGame()
    {
        string json = PlayerPrefs.GetString("SaveData");
        return JsonUtility.FromJson<SaveData>(json);
    }
}
```

#### 2. 成就系统

```csharp
public class AchievementSystem : MonoBehaviour
{
    [System.Serializable]
    public class Achievement
    {
        public string id;
        public string title;
        public string description;
        public bool unlocked;
    }
    
    public void UnlockAchievement(string id)
    {
        // 解锁成就
    }
}
```

#### 3. 多人游戏

使用 Unity Netcode for GameObjects 或 Mirror 网络库

### 打包发布

#### 构建设置

1. **打开构建设置**
   ```
   File > Build Settings
   ```

2. **添加场景**
   ```
   将所有场景添加到 "Scenes In Build" 列表
   ```

3. **选择平台**
   ```
   Windows / Mac / Linux
   ```

4. **播放器设置**
   ```
   Player Settings:
   - Resolution and Presentation
   - Other Settings
   - Publishing Settings
   ```

5. **构建**
   ```
   点击 Build 按钮
   选择输出目录
   ```

#### 发布前检查清单

- [ ] 移除所有调试代码
- [ ] 设置正确的版本号
- [ ] 配置游戏图标
- [ ] 添加启动画面
- [ ] 测试所有功能
- [ ] 性能测试
- [ ] 内存泄漏检查
- [ ] 多分辨率测试

---

## 总结

本开发者指南提供了后室探索游戏的核心系统详解、内容创建流程、优化技巧和调试方法。

建议的开发流程：

1. 熟悉现有系统架构
2. 创建测试场景验证功能
3. 逐步添加新内容
4. 持续优化和测试
5. 打包发布

祝开发顺利！

---

**版本历史**

- v1.0 (2024-01-XX) - 初始版本
- v1.1 (2024-XX-XX) - 添加扩展开发章节

**贡献者**

- [Your Name]

**联系方式**

如有问题，请在 GitHub 仓库提交 Issue。
