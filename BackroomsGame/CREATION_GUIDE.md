# 后室探索游戏 - 制作指南

## 目录

1. [准备工作](#准备工作)
2. [创建第一个可玩场景](#创建第一个可玩场景)
3. [添加敌人](#添加敌人)
4. [放置物品](#放置物品)
5. [创建谜题](#创建谜题)
6. [测试与调试](#测试与调试)
7. [发布游戏](#发布游戏)

---

## 准备工作

### Unity 项目配置

在开始制作游戏之前，需要进行一些基础配置。

#### 1. 项目设置

打开 `Edit > Project Settings`，配置以下内容：

**Player Settings（播放器设置）**
```
Company Name: BackroomsStudio
Product Name: Backrooms Explorer
Version: 0.1.0

Resolution and Presentation:
- Fullscreen Mode: Fullscreen Window
- Default Screen Width: 1920
- Default Screen Height: 1080
- Run In Background: Yes

Other Settings:
- API Compatibility Level: .NET Standard 2.1
- Active Input Handling: Both (支持新旧输入系统)
```

**Physics（物理设置）**
```
配置碰撞层矩阵：
Layer 0: Default
Layer 8: Player
Layer 9: Enemy
Layer 10: Interactable
Layer 11: Ground
Layer 12: Wall
```

**Tags and Layers（标签和层）**
```
添加标签：
- Player
- Enemy
- Interactable
- Item
- Door
- Switch
- ExitZone

添加层：
- Player (8)
- Enemy (9)
- Interactable (10)
- Ground (11)
- Wall (12)
```

#### 2. 导入必要包

打开 `Window > Package Manager`，安装以下包：

- **TextMeshPro**：用于高质量文本渲染
- **Input System**：新版输入系统
- **ProBuilder**：快速原型建模工具
- **Cinemachine**：高级相机系统（可选）
- **Post Processing**：后处理效果（URP版本）

#### 3. 配置 Input System

1. 右键 `Assets/Scripts/Player` 文件夹
2. Create > Input Actions
3. 命名为 `PlayerInputActions`
4. 双击打开 Input Actions 编辑器
5. 创建以下 Action Maps：

```
Action Map: Player
├── Move (Button/Value, Vector2)
├── Look (Button/Value, Vector2)
├── Run (Button)
├── Crouch (Button)
├── Flashlight (Button)
├── Interact (Button)
└── Inventory (Button)

Action Map: UI
├── Navigate (Value, Vector2)
├── Submit (Button)
├── Cancel (Button)
└── Pause (Button)
```

6. 绑定键盘鼠标输入：
```
Move: WASD keys
Look: Mouse Delta
Run: Left Shift
Crouch: Left Ctrl
Flashlight: F
Interact: E
Inventory: Tab
Pause: Escape
```

7. 点击 "Generate C# Class" 生成代码

---

## 创建第一个可玩场景

### 场景设置

#### 步骤1：创建主菜单场景

1. **创建场景**
   ```
   Assets/Scenes/MainMenu.unity
   ```

2. **添加摄像机**
   - 创建 Camera
   - 设置 Clear Flags: Solid Color
   - Background: 黑色

3. **添加UI画布**
   - 右键 Hierarchy > UI > Canvas
   - Canvas Scaler: Scale With Screen Size
   - Reference Resolution: 1920x1080

4. **创建菜单按钮**
   ```
   Canvas
   └── MainPanel
       ├── Title Text: "BACKROOMS EXPLORER"
       ├── New Game Button
       ├── Settings Button
       └── Quit Button
   ```

5. **编写菜单脚本**
   ```csharp
   public class MainMenu : MonoBehaviour
   {
       public void OnNewGameButton()
       {
           SceneManager.LoadScene("Gameplay");
       }
       
       public void OnSettingsButton()
       {
           // 打开设置面板
       }
       
       public void OnQuitButton()
       {
           #if UNITY_EDITOR
           UnityEditor.EditorApplication.isPlaying = false;
           #else
           Application.Quit();
           #endif
       }
   }
   ```

#### 步骤2：创建游戏场景

1. **创建场景**
   ```
   Assets/Scenes/Gameplay.unity
   ```

2. **添加全局管理器**
   
   创建空物体 "Managers"，添加以下子物体：
   
   ```
   Managers
   ├── GameManager
   │   └── GameManager.cs
   ├── UIManager
   │   └── UIManager.cs
   └── AudioManager
       └── AudioManager.cs
   ```

3. **添加光源**
   
   创建 Directional Light：
   ```
   Light Type: Directional
   Intensity: 0.3
   Color: 淡黄色 (模拟荧光灯)
   ```

### 创建玩家

#### 步骤1：创建玩家物体

1. **创建基础结构**
   ```
   Player (Empty Object)
   ├── Camera (Camera)
   │   └── Flashlight (Light - Spot)
   ├── GroundCheck (Empty Object, Y: -1)
   └── Arms (Model - 第一人称手臂)
   ```

2. **添加组件**
   - Character Controller
   - First Person Controller (脚本)
   - Flashlight Controller (脚本)
   - Sanity System (脚本)
   - Audio Source
   - Player Input

3. **配置 Character Controller**
   ```
   Center: (0, 0.9, 0)
   Radius: 0.3
   Height: 1.8
   Skin Width: 0.01
   ```

4. **配置 Camera**
   ```
   Position: (0, 1.6, 0)  // 眼睛高度
   Field of View: 75
   Near Clip Plane: 0.1
   Far Clip Plane: 100
   ```

5. **配置 Flashlight**
   ```
   Type: Spot
   Range: 15
   Spot Angle: 60
   Intensity: 15
   Color: 白色或淡黄色
   Culling Mask: Everything
   ```

6. **保存为预制体**
   ```
   拖动到 Assets/Prefabs/Player.prefab
   ```

#### 步骤2：配置玩家脚本

选择 Player 物体，配置脚本参数：

**FirstPersonController**
```
Walk Speed: 3
Run Speed: 6
Crouch Speed: 1.5
Mouse Sensitivity: 100
Max Stamina: 100
Stamina Drain Rate: 15
Stamina Regen Rate: 20
Ground Check Distance: 0.4
Ground Mask: Ground
```

**FlashlightController**
```
Max Battery: 100
Battery Drain Rate: 2
Flicker Threshold: 20
```

**SanitySystem**
```
Max Sanity: 100
Darkness Drain Rate: 2
Enemy Proximity Drain: 10
Hallucination Threshold: 40
Enemy Layer: Enemy
```

### 创建迷宫

#### 步骤1：创建迷宫预制体

1. **创建墙壁预制体**
   ```
   创建一个 Cube
   命名为 "Wall"
   Scale: (1, 1, 1)
   添加材质
   保存为 Assets/Prefabs/Wall.prefab
   ```

2. **创建地板预制体**
   ```
   创建一个 Plane 或 Quad
   命名为 "Floor"
   Scale: (1, 1, 1)
   添加材质
   保存为 Assets/Prefabs/Floor.prefab
   ```

3. **创建天花板预制体**
   ```
   复制 Floor
   旋转 180 度
   命名为 "Ceiling"
   保存为 Assets/Prefabs/Ceiling.prefab
   ```

4. **创建起点和终点预制体**
   ```
   创建特殊标记物体
   添加粒子效果或特殊材质
   保存为 Assets/Prefabs/StartZone.prefab
   保存为 Assets/Prefabs/ExitZone.prefab
   ```

#### 步骤2：配置迷宫生成器

1. **创建 MazeGenerator 物体**
   ```
   创建空物体
   命名为 "MazeGenerator"
   添加 MazeGenerator.cs 脚本
   ```

2. **配置参数**
   ```
   Maze Width: 20
   Maze Height: 20
   Cell Size: 4
   Wall Height: 3
   Wall Thickness: 0.3
   Random Seed: -1 (随机种子)
   Decoration Density: 0.1
   ```

3. **分配预制体引用**
   ```
   Wall Prefab: Wall
   Floor Prefab: Floor
   Ceiling Prefab: Ceiling
   Start Zone Prefab: StartZone
   Exit Zone Prefab: ExitZone
   ```

4. **测试生成**
   ```
   右键 MazeGenerator 组件
   选择 "Generate Maze"
   检查迷宫是否正确生成
   ```

#### 步骤3：烘焙 NavMesh

1. **标记可行走表面**
   ```
   选择所有地板物体
   设置为 "Navigation Static"
   ```

2. **打开 Navigation 窗口**
   ```
   Window > AI > Navigation
   ```

3. **配置烘焙设置**
   ```
   Agent Radius: 0.5
   Agent Height: 2
   Max Slope: 45
   Step Height: 0.4
   ```

4. **烘焙导航网格**
   ```
   点击 Bake 按钮
   等待烘焙完成
   检查蓝色区域是否覆盖迷宫
   ```

---

## 添加敌人

### 创建追踪者 (Stalker)

#### 步骤1：创建基础模型

1. **创建或导入模型**
   ```
   使用简单几何体作为原型
   或导入3D模型
   ```

2. **添加组件**
   ```
   - NavMesh Agent
   - Stalker Entity (脚本)
   - Audio Source
   - Capsule Collider
   ```

3. **配置 NavMesh Agent**
   ```
   Speed: 3.5
   Angular Speed: 120
   Acceleration: 8
   Stopping Distance: 2
   Radius: 0.5
   Height: 2
   ```

4. **配置 StalkerEntity 脚本**
   ```
   Max Health: 100
   Move Speed: 3
   Detection Range: 15
   Attack Range: 2
   Chase Speed: 5
   Search Duration: 10
   Attack Cooldown: 2
   Player Layer: Player
   ```

#### 步骤2：创建巡逻点

1. **创建巡逻路径**
   ```
   创建空物体 "PatrolPath"
   添加多个子物体作为巡逻点
   PatrolPath
   ├── Point1
   ├── Point2
   ├── Point3
   └── Point4
   ```

2. **配置巡逻点**
   ```
   将巡逻点位置放置在迷宫通道中
   确保所有点在 NavMesh 上
   ```

3. **分配巡逻点**
   ```
   选择 Stalker 物体
   在 StalkerEntity 组件中
   将巡逻点拖入 Patrol Points 数组
   ```

#### 步骤3：添加音效

1. **准备音效文件**
   ```
   添加敌人音效到 Assets/Audio/Enemy/
   - idle_1.wav, idle_2.wav
   - chase_1.wav, chase_2.wav
   - attack.wav
   ```

2. **配置音效**
   ```
   在 StalkerEntity 组件中
   Idle Sounds: 添加idle音效
   Chase Sounds: 添加chase音效
   Attack Sounds: 添加attack音效
   Sound Interval: 5
   ```

#### 步骤4：保存预制体

```
将配置好的 Stalker 保存为
Assets/Prefabs/Enemies/Stalker.prefab
```

### 创建徘徊者 (Wanderer)

#### 步骤1：创建基础模型

1. **创建模型**
   ```
   与 Stalker 类似
   但使用不同的外观
   ```

2. **添加组件**
   ```
   - NavMesh Agent
   - Wanderer Entity (脚本)
   - Audio Source
   - Capsule Collider
   ```

3. **配置 WandererEntity 脚本**
   ```
   Max Health: 80
   Move Speed: 2
   Detection Range: 8
   Attack Range: 2
   Wander Speed: 1.5
   Wander Radius: 10
   Attack Cooldown: 3
   ```

#### 步骤2：保存预制体

```
保存为 Assets/Prefabs/Enemies/Wanderer.prefab
```

### 创建埋伏者 (Ambusher)

#### 步骤1：创建基础模型

1. **创建模型**
   ```
   创建蜘蛛状或爬行生物
   低矮、隐蔽的外观
   ```

2. **添加组件**
   ```
   - NavMesh Agent
   - Ambusher Entity (脚本)
   - Audio Source
   - Capsule Collider
   ```

3. **配置 AmbusherEntity 脚本**
   ```
   Max Health: 60
   Move Speed: 2
   Detection Range: 5
   Attack Range: 3
   Ambush Wait Time: 30
   Attack Speed: 8
   Retreat Distance: 15
   ```

#### 步骤2：创建埋伏点

1. **标记埋伏点**
   ```
   在迷宫中创建空物体作为埋伏点
   选择黑暗的角落
   放置在玩家必经之路附近
   ```

2. **分配埋伏点**
   ```
   选择 Ambusher 物体
   将埋伏点拖入 Hide Spots 数组
   ```

#### 步骤3：保存预制体

```
保存为 Assets/Prefabs/Enemies/Ambusher.prefab
```

---

## 放置物品

### 创建钥匙物品

#### 步骤1：创建钥匙模型

1. **创建或导入钥匙模型**
   ```
   使用简单几何体或导入3D模型
   Scale: (0.1, 0.1, 0.1)
   ```

2. **添加组件**
   ```
   - Mesh Renderer
   - Sphere Collider (Is Trigger: True)
   - Pickup Item (脚本)
   ```

3. **创建 ItemData**
   ```
   右键 Assets/ScriptableObjects
   Create > Game > Item Data
   命名为 "KeyCard"
   配置：
   - Item Name: Key Card
   - Item Type: Key
   - Description: Required to exit the Backrooms
   - Icon: 添加图标
   ```

4. **配置 PickupItem**
   ```
   Item Data: KeyCard
   Rotate Item: True
   Rotation Speed: 50
   Bob Speed: 2
   Bob Height: 0.2
   ```

5. **保存预制体**
   ```
   保存为 Assets/Prefabs/Items/KeyCard.prefab
   ```

### 创建电池物品

#### 步骤1：创建电池模型

1. **创建模型**
   ```
   使用圆柱体或导入模型
   Scale: (0.05, 0.1, 0.05)
   ```

2. **配置 PickupItem**
   ```
   Item Data: Battery
   其他配置与钥匙类似
   ```

#### 步骤2：保存预制体

```
保存为 Assets/Prefabs/Items/Battery.prefab
```

### 在场景中放置物品

1. **确定物品位置**
   ```
   在迷宫中手动放置
   或编写脚本随机生成
   ```

2. **放置钥匙**
   ```
   将钥匙放置在迷宫不同区域
   确保玩家需要探索大部分区域
   建议位置：
   - 死胡同
   - 特殊房间
   - 敌人附近（增加风险）
   ```

3. **放置其他物品**
   ```
   电池：分散放置在通道中
   药物：稀有放置
   文档：放置在显眼位置
   ```

---

## 创建谜题

### 创建可交互门

#### 步骤1：创建门模型

1. **创建门框架**
   ```
   使用 Cube 创建门框
   Scale: (1.2, 2.5, 0.1)
   ```

2. **创建门板**
   ```
   使用 Cube 创建门板
   Scale: (1, 2.3, 0.05)
   添加 Hinge Joint（可选）
   ```

3. **添加组件**
   ```
   - Animator (控制开关动画)
   - Audio Source
   - Box Collider
   - Interactable Door (脚本)
   ```

4. **创建动画**
   ```
   创建开门/关门动画
   创建 Animator Controller
   添加参数: IsOpen (Bool)
   状态转换: Closed <-> Open
   ```

5. **配置 InteractableDoor**
   ```
   Is Locked: True
   Required Key Type: Key
   Keys Required: 1
   Door Animator: 门板上的 Animator
   Open Sound: 开门音效
   Close Sound: 关门音效
   Locked Sound: 锁定音效
   ```

6. **保存预制体**
   ```
   保存为 Assets/Prefabs/Interactables/LockedDoor.prefab
   ```

### 创建开关谜题

#### 步骤1：创建开关模型

1. **创建开关模型**
   ```
   使用简单几何体
   添加交互提示
   ```

2. **添加组件**
   ```
   - Mesh Renderer
   - Box Collider
   - Interactable Switch (脚本)
   - Audio Source
   ```

3. **配置 InteractableSwitch**
   ```
   Is One Time Use: False
   Switch Renderer: 开关的 Mesh Renderer
   On Material: 开启状态材质
   Off Material: 关闭状态材质
   Switch Sound: 开关音效
   ```

4. **关联控制对象**
   ```
   将要控制的物体拖入 Controlled Objects 数组
   例如：灯光、门、机关等
   ```

#### 步骤2：创建谜题场景

1. **设计谜题**
   ```
   示例：三开关谜题
   玩家需要按正确顺序激活三个开关
   才能打开通往下一区域的门
   ```

2. **创建谜题控制器**
   ```csharp
   public class ThreeSwitchPuzzle : MonoBehaviour
   {
       public InteractableSwitch[] switches;
       public InteractableDoor targetDoor;
       
       private int[] correctSequence = { 0, 1, 2 };
       private List<int> enteredSequence = new List<int>();
       
       public void OnSwitchActivated(int switchIndex)
       {
           enteredSequence.Add(switchIndex);
           
           if (enteredSequence.Count == 3)
           {
               CheckSequence();
           }
       }
       
       private void CheckSequence()
       {
           bool correct = true;
           
           for (int i = 0; i < 3; i++)
           {
               if (enteredSequence[i] != correctSequence[i])
               {
                   correct = false;
                   break;
               }
           }
           
           if (correct)
           {
               targetDoor.ForceUnlock();
               UIManager.Instance.ShowMessage("Puzzle solved!");
           }
           else
           {
               // 重置谜题
               enteredSequence.Clear();
               UIManager.Instance.ShowMessage("Wrong sequence. Try again.");
           }
       }
   }
   ```

---

## 测试与调试

### 测试清单

#### 基础功能测试

- [ ] 玩家移动流畅
- [ ] 视角控制正常
- [ ] 奔跑功能正常
- [ ] 蹲伏功能正常
- [ ] 体力系统正常
- [ ] 手电筒开关正常
- [ ] 电量消耗正常
- [ ] 理智系统正常
- [ ] 幻觉效果正常

#### 迷宫测试

- [ ] 迷宫生成正确
- [ ] 无死循环或死路
- [ ] 墙壁碰撞正常
- [ ] NavMesh 烘焙完整
- [ ] 起点终点标记清晰

#### 敌人测试

- [ ] 敌人移动正常
- [ ] AI 状态切换正确
- [ ] 追踪功能正常
- [ ] 攻击功能正常
- [ ] 音效播放正常
- [ ] 受伤和死亡正常

#### 物品测试

- [ ] 物品拾取正常
- [ ] 物品计数正确
- [ ] 物品效果生效
- [ ] UI 更新正确

#### UI测试

- [ ] HUD 显示正确
- [ ] 菜单功能正常
- [ ] 暂停功能正常
- [ ] 游戏结束流程正常
- [ ] 胜利流程正常

### 性能测试

#### 帧率测试

1. **打开统计面板**
   ```
   Game 视图 > Stats
   ```

2. **检查指标**
   ```
   FPS: 目标 60+
   Batches: 尽量低
   Triangles: < 100K
   Verts: < 500K
   ```

3. **使用 Profiler**
   ```
   Window > Analysis > Profiler
   记录性能数据
   分析瓶颈
   ```

#### 内存测试

1. **使用 Memory Profiler**
   ```
   Window > Analysis > Memory Profiler
   ```

2. **检查内存占用**
   ```
   Total Memory: < 500MB
   Texture Memory: < 200MB
   Mesh Memory: < 100MB
   ```

### 调试技巧

#### 常用调试方法

1. **控制台日志**
   ```csharp
   Debug.Log("Message");
   Debug.LogWarning("Warning");
   Debug.LogError("Error");
   ```

2. **可视化调试**
   ```csharp
   private void OnDrawGizmos()
   {
       Gizmos.color = Color.red;
       Gizmos.DrawWireSphere(transform.position, 5f);
   }
   ```

3. **断点调试**
   ```
   在 Visual Studio 中设置断点
   Attach to Unity
   运行游戏触发断点
   ```

---

## 发布游戏

### 构建准备

#### 1. 游戏优化

- [ ] 移除所有调试代码
- [ ] 关闭不必要的日志
- [ ] 优化资源大小
- [ ] 压缩纹理和音频
- [ ] 设置正确的 Quality Level

#### 2. 图标和启动画面

```
创建游戏图标：
- 尺寸: 256x256, 128x128, 64x64, 32x32, 16x16
- 格式: PNG
- 主题: 恐怖、神秘

创建启动画面：
- 尺寸: 1920x1080
- 格式: PNG
- 内容: 游戏标题、Logo
```

#### 3. 版本信息

```
打开 Edit > Project Settings > Player

Version: 1.0.0
Bundle Version Code: 1
Product Name: Backrooms Explorer
Company Name: BackroomsStudio
```

### 构建设置

#### Windows 平台

1. **打开构建设置**
   ```
   File > Build Settings
   ```

2. **选择平台**
   ```
   选择 PC, Mac & Linux Standalone
   Target Platform: Windows
   Architecture: x86_64
   ```

3. **添加场景**
   ```
   将所有场景拖入 "Scenes In Build"
   确保顺序正确：
   0. MainMenu
   1. Gameplay
   ```

4. **播放器设置**
   ```
   Resolution:
   - Fullscreen Mode: Fullscreen Window
   - Default Screen Width: 1920
   - Default Screen Height: 1080
   
   Other Settings:
   - Scripting Runtime Version: .NET 4.x Equivalent
   - API Compatibility Level: .NET Standard 2.1
   - IL2CPP (可选，更安全但构建慢)
   ```

5. **构建**
   ```
   点击 Build 按钮
   选择输出目录
   等待构建完成
   ```

#### Mac 平台

```
类似 Windows 设置
Target Platform: macOS
Architecture: Intel 64-bit 或 Apple Silicon
```

### 发布前检查

#### 最终测试清单

- [ ] 游戏从头到尾可玩
- [ ] 无崩溃和错误
- [ ] 性能达标
- [ ] 音效完整
- [ ] UI 显示正确
- [ ] 存档功能正常（如有）
- [ ] 所有物品可拾取
- [ ] 所有敌人正常工作
- [ ] 谜题可解
- [ ] 胜利和失败流程正常

#### 文件大小检查

```
Windows Build 目标大小: < 500MB
Mac Build 目标大小: < 600MB
```

### 发布渠道

#### Steam

1. 注册 Steam 开发者账号
2. 支付 $100 费用
3. 创建游戏页面
4. 上传构建版本
5. 等待审核

#### itch.io

1. 注册账号
2. 创建游戏项目
3. 上传构建文件
4. 设置价格（可免费）
5. 立即发布

#### Game Jolt

1. 注册账号
2. 创建游戏
3. 上传文件
4. 发布

---

## 总结

通过本制作指南，你已经学会了：

✅ 创建完整的游戏场景
✅ 配置玩家控制系统
✅ 生成程序化迷宫
✅ 添加不同类型的敌人
✅ 放置可拾取物品
✅ 创建交互式谜题
✅ 测试和调试游戏
✅ 构建和发布游戏

### 下一步建议

1. **添加更多内容**
   - 更多敌人类型
   - 更复杂的谜题
   - 更多物品和能力
   - 多关卡设计

2. **改进视觉效果**
   - 添加后处理效果
   - 改进材质和光照
   - 添加粒子效果
   - 制作过场动画

3. **优化游戏体验**
   - 平衡游戏难度
   - 改进音效设计
   - 添加教程
   - 优化性能

4. **添加剧情元素**
   - 收集文档揭示故事
   - 添加NPC对话
   - 多结局设计
   - 隐藏内容

祝你的游戏开发顺利！

---

**版本历史**

- v1.0 (2024-01-XX) - 初始版本

**贡献者**

- [Your Name]

**相关资源**

- Unity 官方文档: https://docs.unity3d.com/
- Unity Learn: https://learn.unity.com/
- 后室 Wiki: https://backrooms.fandom.com/
