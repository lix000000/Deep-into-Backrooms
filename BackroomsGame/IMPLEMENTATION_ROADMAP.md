# 后室探索游戏 - 实施路线图

## 总览：从代码到可玩游戏

这个文档将告诉你**具体怎么做**才能让这个项目真正运行起来。

---

## 阶段一：环境准备（15分钟）

### 1.1 安装Unity

**如果没有Unity，先安装：**

1. 下载 Unity Hub：https://unity.com/download
2. 安装 Unity Hub
3. 打开 Unity Hub → Installs → Install Editor
4. 选择 **Unity 2021.3 LTS**（推荐）或 Unity 2022.3 LTS
5. 勾选模块：
   - Windows Build Support (IL2CPP)
   - Visual Studio (如果没有IDE)

### 1.2 打开项目

1. 打开 Unity Hub
2. 点击 **Open** 或 **Add**
3. 浏览到 `BackroomsGame` 文件夹
4. 选择该文件夹并确认
5. 等待Unity导入项目（首次需要3-5分钟）

**⚠️ 预期看到的警告：**
```
Some scripts have compilation errors.
```
这是正常的，因为还缺少一些引用。

---

## 阶段二：修复脚本错误（30分钟）

### 2.1 安装必要的Package

打开 `Window → Package Manager`：

**必须安装：**
1. **TextMeshPro**（UI文本）
   - 搜索 "TextMesh Pro"
   - 点击 Install
   - 安装后会弹出 TMP Importer，点击 Import TMP Essentials

2. **Input System**（输入系统）
   - 搜索 "Input System"
   - 点击 Install
   - 安装后会提示重启Unity，点击 Yes

**推荐安装（可选）：**
- ProBuilder（快速建模）
- Post Processing（后处理效果）

### 2.2 创建Input Actions文件

**创建输入配置文件：**

1. 在 Project 窗口，导航到 `Assets/Scripts/Player`
2. 右键 → Create → Input Actions
3. 命名为 `PlayerInputActions`
4. 双击打开 Input Actions 编辑器

**添加 Action Maps：**

```
Action Maps: [Player]

Actions:
├── Move
│   └── Binding: WASD keys (2D Vector)
│       ├── W: Up
│       ├── S: Down
│       ├── A: Left
│       └── D: Right
│
├── Look
│   └── Binding: Mouse Delta (Vector 2)
│
├── Run
│   └── Binding: Left Shift [Press]
│
├── Crouch
│   └── Binding: Left Ctrl [Press]
│
├── Flashlight
│   └── Binding: F [Press]
│
├── Interact
│   └── Binding: E [Press]
│
└── Inventory
    └── Binding: Tab [Press]
```

**配置每个Action：**
- Move: Action Type = Value, Control Type = Vector2
- Look: Action Type = Value, Control Type = Vector2
- Run: Action Type = Button
- Crouch: Action Type = Button
- Flashlight: Action Type = Button
- Interact: Action Type = Button
- Inventory: Action Type = Button

**生成C#类：**
1. 点击 Input Actions 编辑器上方的 "Generate C# Class"
2. 确认文件路径：`Assets/Scripts/Player/PlayerInputActions.cs`
3. 点击 Apply

### 2.3 配置Tags和Layers

**添加Tags：**

1. 打开 `Edit → Project Settings → Tags and Layers`
2. 展开 Tags
3. 点击 + 号添加以下Tags：
   - Player
   - Enemy
   - Interactable
   - Item
   - Ground
   - Wall

**添加Layers：**

在同一个窗口，展开 Layers：

```
Layer 8: Player
Layer 9: Enemy
Layer 10: Interactable
Layer 11: Ground
Layer 12: Wall
```

### 2.4 设置碰撞矩阵

1. 打开 `Edit → Project Settings → Physics`
2. 滚动到底部的 Layer Collision Matrix
3. 取消不必要的碰撞检测：
   - Player vs Player: 取消
   - Enemy vs Enemy: 取消（如果不需要敌人之间碰撞）
   - Enemy vs Enemy: 保持（如果需要敌人之间碰撞）

---

## 阶段三：创建预制体（1小时）

### 3.1 创建材质

**创建基础材质：**

1. 在 Project 窗口，导航到 `Assets/Materials`
2. 右键 → Create → Material

**创建以下材质：**

**墙壁材质 (WallMaterial)：**
```
Shader: Standard
Albedo Color: 淡黄色 (R:255, G:253, B:208)
Metallic: 0
Smoothness: 0.3
```

**地板材质 (FloorMaterial)：**
```
Shader: Standard
Albedo Color: 灰黄色 (R:200, G:190, B:150)
Metallic: 0
Smoothness: 0.1
```

**天花板材质 (CeilingMaterial)：**
```
Shader: Standard
Albedo Color: 浅灰色 (R:180, G:180, B:180)
Metallic: 0
Smoothness: 0.2
```

### 3.2 创建墙壁预制体

**步骤：**

1. 在 Hierarchy 中，右键 → 3D Object → Cube
2. 重命名为 `Wall`
3. 设置 Transform：
   ```
   Position: (0, 0, 0)
   Rotation: (0, 0, 0)
   Scale: (1, 1, 1)
   ```
4. 添加材质：
   - 拖动 WallMaterial 到 Wall 物体上
5. 设置 Layer 为 `Wall`
6. 确保有 Box Collider 组件
7. 在 Project 窗口，导航到 `Assets/Prefabs`
8. 将 Wall 物体从 Hierarchy 拖到 Prefabs 文件夹
9. 在弹出对话框点击 "Original Prefab"
10. 删除 Hierarchy 中的 Wall 物体

### 3.3 创建地板预制体

**步骤：**

1. 在 Hierarchy 中，右键 → 3D Object → Plane
2. 重命名为 `Floor`
3. 设置 Transform：
   ```
   Position: (0, 0, 0)
   Rotation: (0, 0, 0)
   Scale: (1, 1, 1)
   ```
4. 添加材质：FloorMaterial
5. 设置 Layer 为 `Ground`
6. 确保有 Mesh Collider 组件
7. 保存为预制体到 `Assets/Prefabs/Floor`
8. 删除场景中的物体

### 3.4 创建天花板预制体

**步骤：**

1. 在 Hierarchy 中，右键 → 3D Object → Plane
2. 重命名为 `Ceiling`
3. 设置 Transform：
   ```
   Position: (0, 3, 0)  # 高度3米
   Rotation: (180, 0, 0)  # 翻转
   Scale: (1, 1, 1)
   ```
4. 添加材质：CeilingMaterial
5. 保存为预制体
6. 删除场景中的物体

### 3.5 创建钥匙预制体

**步骤：**

1. 在 Hierarchy 中，右键 → 3D Object → Cube
2. 重命名为 `KeyCard`
3. 设置 Transform Scale: (0.2, 0.2, 0.05)
4. 添加材质（黄色或金色）
5. 添加组件：
   - Box Collider（勾选 Is Trigger）
   - Rigidbody（勾选 Use Gravity = false）
6. 添加脚本：PickupItem（从 `Assets/Scripts/Puzzle` 拖入）

**创建ItemData：**

1. 在 Project 窗口，导航到 `Assets/ScriptableObjects`（如果不存在就创建）
2. 右键 → Create → Game → Item Data
   - 如果没有这个选项，跳过此步，我们稍后创建

3. 配置 PickupItem 脚本（暂时手动设置）：
   ```
   Item Name: Key Card
   Item Type: Key
   Rotate Item: True
   Rotation Speed: 50
   Bob Speed: 2
   Bob Height: 0.2
   ```

4. 保存为预制体到 `Assets/Prefabs/Items/KeyCard`

### 3.6 创建电池预制体

**类似钥匙，但：**
- 名称：Battery
- Scale: (0.05, 0.1, 0.05)
- 颜色：绿色或蓝色
- Item Type: Battery

---

## 阶段四：创建玩家（30分钟）

### 4.1 创建玩家物体

**在空场景中：**

1. 创建新场景：`File → New Scene`
2. 保存为 `Assets/Scenes/TestScene`
3. 删除默认的 Main Camera

**创建玩家结构：**

```
Player (空物体)
├── Camera (Camera)
│   ├── Flashlight (Light)
│   └── SanityVignette (UI Image - 用于理智效果)
└── GroundCheck (空物体)
```

**详细步骤：**

**1. 创建Player根物体：**
- Hierarchy 右键 → Create Empty
- 命名为 `Player`
- Tag 设置为 `Player`
- Layer 设置为 `Player`
- Position: (0, 1, 0)

**2. 添加组件到Player：**
- Character Controller
- First Person Controller（拖入脚本）
- Flashlight Controller（拖入脚本）
- Sanity System（拖入脚本）
- Player Input（添加组件）
- Audio Source

**3. 配置Character Controller：**
```
Center: (0, 0.9, 0)
Radius: 0.3
Height: 1.8
Skin Width: 0.01
Min Move Distance: 0.001
```

**4. 创建Camera子物体：**
- 右键 Player → Camera
- Position: (0, 0.6, 0)  # 相对于Player
- Clear Flags: Solid Color
- Background: 黑色
- Field of View: 75
- Near Clip Plane: 0.1
- Far Clip Plane: 100

**5. 创建Flashlight子物体：**
- 右键 Camera → Light
- Type: Spot
- Range: 15
- Spot Angle: 60
- Intensity: 15
- Color: 淡黄色
- Culling Mask: Everything
- Render Mode: Important

**6. 创建GroundCheck子物体：**
- 右键 Player → Create Empty
- Position: (0, -1, 0)
- 这个物体用于检测地面

**7. 创建SanityVignette（可选）：**
- 在 Camera 下创建 Canvas
- Canvas Render Mode: Screen Space - Camera
- 在 Canvas 下创建 UI → Image
- 设置为红色半透明圆形，用于低理智效果

### 4.2 配置玩家脚本

**选择Player物体，配置脚本：**

**FirstPersonController：**
```
Walk Speed: 3
Run Speed: 6
Crouch Speed: 1.5
Mouse Sensitivity: 100
Min Vertical Angle: -90
Max Vertical Angle: 90
Player Camera: 拖入 Camera 子物体
Ground Check Distance: 0.4
Ground Mask: Ground

Stamina Settings:
- Max Stamina: 100
- Stamina Drain Rate: 15
- Stamina Regen Rate: 20
- Stamina Regen Delay: 2
```

**FlashlightController：**
```
Flashlight Light: 拖入 Flashlight 子物体
Max Battery: 100
Battery Drain Rate: 2
Min Intensity To Work: 5
Max Intensity: 15
Enable Flicker At Low Battery: True
Flicker Threshold: 20
```

**SanitySystem：**
```
Max Sanity: 100
Darkness Drain Rate: 2
Enemy Proximity Drain: 10
Enemy Proximity Range: 10
Enemy Layer: Enemy
Hallucination Threshold: 40
Player Camera: 拖入 Camera 子物体
Sanity Vignette: 拖入 SanityVignette（如果有）
```

**PlayerInput：**
```
Actions: 选择 PlayerInputActions
Default Map: Player
Behavior: Invoke Unity Events
```

**配置PlayerInput的事件：**
- 展开 Events
- 找到 Player.Move → 点击 + 号 → 拖入 Player → 选择 FirstPersonController.OnMove
- Player.Look → FirstPersonController.OnLook
- Player.Run → FirstPersonController.OnRun
- Player.Crouch → FirstPersonController.OnCrouch
- Player.Flashlight → FirstPersonController.OnFlashlight
- Player.Interact → FirstPersonController.OnInteract

### 4.3 保存玩家预制体

1. 在 Project 窗口，导航到 `Assets/Prefabs`
2. 将 Player 从 Hierarchy 拖入 Prefabs 文件夹
3. 保存为 `Player.prefab`

---

## 阶段五：创建测试场景（30分钟）

### 5.1 创建简单测试迷宫

**手动创建一个小迷宫来测试：**

1. 创建新场景或使用 TestScene
2. 拖入 Player 预制体
3. 创建地面：
   - Plane
   - Position: (0, 0, 0)
   - Scale: (20, 1, 20)
   - Layer: Ground
   - 添加 Floor Material

4. 创建几面墙：
   - 复制 Wall 预制体到场景
   - 放置在不同位置
   - Layer: Wall

5. 添加光源：
   - Directional Light
   - Intensity: 0.3

### 5.2 测试基础功能

**按 Play 按钮，测试：**

✅ 检查清单：
- [ ] 玩家可以移动（WASD）
- [ ] 视角可以旋转（鼠标）
- [ ] 可以奔跑（Shift）
- [ ] 体力条正常消耗和恢复
- [ ] 手电筒可以开关（F键）
- [ ] 电量正常消耗
- [ ] 玩家不会穿墙

**如果遇到问题：**
- 检查 Player Input 的 Actions 是否正确设置
- 检查脚本引用是否完整
- 查看控制台错误信息

---

## 阶段六：配置迷宫生成器（45分钟）

### 6.1 创建MazeGenerator场景

1. 创建新场景：`Assets/Scenes/Gameplay`
2. 拖入 Player 预制体
3. 创建空物体命名为 `MazeGenerator`
4. 添加 `MazeGenerator` 脚本

### 6.2 配置MazeGenerator

**参数设置：**
```
Maze Width: 10
Maze Height: 10
Cell Size: 4
Wall Height: 3
Wall Thickness: 0.3

Prefabs:
- Wall Prefab: 拖入 Wall 预制体
- Floor Prefab: 拖入 Floor 预制体
- Ceiling Prefab: 拖入 Ceiling 预制体
- Start Zone Prefab: 可选
- Exit Zone Prefab: 可选

Generation:
- Generate On Start: True
- Random Seed: -1
- Decoration Density: 0.1
```

### 6.3 生成并测试迷宫

1. 运行游戏
2. 迷宫应该自动生成
3. 停止游戏

**如果迷宫生成有问题：**
- 检查预制体引用是否正确
- 查看控制台错误
- 检查 Wall Prefab 的 Scale 是否为 (1,1,1)

### 6.4 烘焙NavMesh

**导航网格让敌人能够移动：**

1. 运行游戏生成迷宫
2. 暂停游戏（不要停止）
3. 打开 `Window → AI → Navigation`
4. 在 Hierarchy 中，选择所有 Floor 物体：
   - 在 MazeGenerator 物体下找到生成的地板
   - 或者使用搜索：Hierarchy 搜索框输入 "Floor"
   
5. 在 Inspector 中：
   - 勾选 `Navigation Static`
   
6. 在 Navigation 窗口：
   - Agents 标签：确认有默认 Agent
   - Bake 标签：
     ```
     Agent Radius: 0.5
     Agent Height: 2
     Max Slope: 45
     Step Height: 0.4
     ```
   - 点击 `Bake` 按钮

7. 等待烘焙完成（蓝色区域表示可行走）
8. 停止游戏

**⚠️ 问题：迷宫每次都重新生成**

解决方案：临时禁用 MazeGenerator 脚本，手动放置一些墙和地板进行测试。

---

## 阶段七：创建敌人（1小时）

### 7.1 创建追踪者 (Stalker)

**步骤：**

1. 创建空场景或使用 Gameplay 场景
2. 创建空物体命名为 `Stalker`
3. 添加 3D 模型（或临时用 Capsule）
4. 添加组件：
   - Nav Mesh Agent
   - Capsule Collider
   - Stalker Entity（拖入脚本）
   - Audio Source

**配置Nav Mesh Agent：**
```
Speed: 3.5
Angular Speed: 120
Acceleration: 8
Stopping Distance: 2
Radius: 0.5
Height: 2
```

**配置StalkerEntity：**
```
Max Health: 100
Move Speed: 3
Detection Range: 15
Attack Range: 2
Chase Speed: 5
Search Duration: 10
Lose Player Distance: 15
Attack Cooldown: 2
Player Layer: Player
```

**创建巡逻点：**

1. 创建空物体 `PatrolPath`
2. 创建子物体 Point1, Point2, Point3, Point4
3. 将这些点放置在迷宫中
4. 选择 Stalker
5. 在 StalkerEntity 的 Patrol Points 数组中添加这4个点

**保存预制体：**
- 保存到 `Assets/Prefabs/Enemies/Stalker.prefab`

### 7.2 测试敌人

1. 确保场景中有 NavMesh
2. 放置一个 Stalker 在迷宫中
3. 运行游戏
4. 观察敌人行为：
   - 应该在巡逻点之间移动
   - 看到玩家后开始追踪
   - 靠近玩家时攻击

---

## 阶段八：创建游戏管理器和UI（1小时）

### 8.1 创建GameManager

1. 在 Gameplay 场景中，创建空物体 `GameManager`
2. 添加 `GameManager` 脚本
3. 拖入 Player 引用
4. 设置：
   ```
   Keys Required: 3
   ```

### 8.2 创建UI Canvas

**创建HUD：**

1. 右键 Hierarchy → UI → Canvas
2. Canvas Scaler:
   ```
   UI Scale Mode: Scale With Screen Size
   Reference Resolution: 1920 x 1080
   Match: 0.5
   ```
3. 创建以下UI元素：

```
Canvas
├── HUD Panel
│   ├── Stamina Bar (Slider)
│   ├── Sanity Bar (Slider)
│   ├── Battery Bar (Slider)
│   └── Keys Text (TextMeshPro)
│
├── Message Panel
│   └── Message Text (TextMeshPro)
│
├── Pause Menu (默认不激活)
│   ├── Resume Button
│   ├── Restart Button
│   └── Quit Button
│
├── Game Over Menu (默认不激活)
│   ├── Text: "Game Over"
│   └── Restart Button
│
└── Victory Menu (默认不激活)
    ├── Text: "You Escaped!"
    └── Main Menu Button
```

**配置Sliders：**
- 每个Slider需要：
  - Background (Image)
  - Fill Area → Fill (Image)
  - Handle Slide Area (可删除)

### 8.3 配置UIManager

1. 将 `UIManager` 脚本添加到 Canvas 或 GameManager
2. 配置所有引用：
   ```
   Stamina Bar: 拖入对应的 Slider
   Sanity Bar: 拖入对应的 Slider
   Battery Bar: 拖入对应的 Slider
   Keys Text: 拖入对应的 Text
   Message Panel: 拖入对应的面板
   Message Text: 拖入对应的 Text
   Pause Menu: 拖入对应的面板
   ...
   ```

### 8.4 连接按钮事件

**每个按钮需要配置 OnClick 事件：**

- Resume Button → UIManager.OnResumeButton
- Restart Button → UIManager.OnRestartButton
- Quit Button → UIManager.OnQuitButton

---

## 阶段九：整合测试（1小时）

### 9.1 创建完整的Gameplay场景

**场景结构：**

```
Gameplay Scene
├── Player
├── MazeGenerator
├── GameManager
├── UIManager (Canvas)
├── AudioManager
├── Directional Light
└── Enemies (放置在迷宫中)
    ├── Stalker
    ├── Wanderer
    └── Ambusher
```

### 9.2 完整测试流程

**运行游戏并测试：**

1. ✅ 移动和视角控制
2. ✅ 手电筒开关和电量
3. ✅ 体力系统
4. ✅ 理智系统（进入黑暗区域）
5. ✅ 迷宫生成
6. ✅ 敌人巡逻和追踪
7. ✅ 物品拾取
8. ✅ UI显示更新
9. ✅ 暂停菜单（ESC键）
10. ✅ 游戏结束/胜利流程

---

## 阶段十：优化和发布（可选）

### 10.1 性能优化

- 使用对象池重用墙壁和地板
- 添加 LOD (Level of Detail)
- 启用遮挡剔除
- 优化材质和纹理

### 10.2 添加音效

- 准备音效文件
- 导入到 `Assets/Audio`
- 配置 AudioManager
- 为敌人添加音效

### 10.3 视觉效果

- 添加雾效
- 使用后处理（Bloom, Vignette）
- 改进材质和光照

### 10.4 打包发布

1. `File → Build Settings`
2. 添加场景
3. 选择平台
4. 点击 Build

---

## 常见问题排查

### 问题1：脚本编译错误

**检查：**
- Input System 是否已安装
- TextMeshPro 是否已安装
- Tags 和 Layers 是否已配置

### 问题2：玩家无法移动

**检查：**
- Player Input 的 Actions 是否设置
- 事件是否正确绑定
- Character Controller 是否正确配置

### 问题3：敌人不移动

**检查：**
- NavMesh 是否已烘焙
- NavMeshAgent 是否正确配置
- 敌人是否在 NavMesh 上

### 问题4：手电筒不工作

**检查：**
- FlashlightController 的引用是否正确
- Light 组件是否正确配置
- 按 F 键是否触发

### 问题5：物品无法拾取

**检查：**
- Collider 的 Is Trigger 是否勾选
- PickupItem 脚本是否正确配置
- 玩家标签是否为 "Player"

---

## 时间估算

| 阶段 | 时间 | 说明 |
|------|------|------|
| 环境准备 | 15分钟 | 安装Unity和Packages |
| 修复脚本 | 30分钟 | Input System配置 |
| 创建预制体 | 1小时 | 墙壁、地板、物品 |
| 创建玩家 | 30分钟 | 配置所有组件 |
| 测试场景 | 30分钟 | 手动测试基础功能 |
| 迷宫生成器 | 45分钟 | 程序化生成 |
| 创建敌人 | 1小时 | AI配置 |
| UI系统 | 1小时 | HUD和菜单 |
| 整合测试 | 1小时 | 完整流程测试 |
| **总计** | **6-7小时** | |

---

## 下一步建议

**完成基础版本后：**

1. **添加音效和音乐** - 增强氛围
2. **改进视觉效果** - 材质、光照、后处理
3. **平衡游戏难度** - 调整敌人参数
4. **添加更多内容** - 新敌人、物品、谜题
5. **优化性能** - 对象池、LOD、遮挡剔除
6. **测试和修复Bug** - 全面测试
7. **打包发布** - 构建可执行文件

---

## 总结

这个实施路线图提供了从零开始构建项目的具体步骤。关键要点：

1. **先配置环境** - Unity和必要的Packages
2. **创建基础预制体** - 墙壁、地板、物品
3. **配置玩家** - 最核心的部分
4. **测试基础功能** - 确保移动、手电筒等正常
5. **逐步添加系统** - 迷宫、敌人、UI
6. **持续测试** - 每完成一个系统就测试

**记住：** 这是一个迭代过程，不需要一次性完成所有功能。先让基础功能运行起来，再逐步添加和完善。

祝开发顺利！🎮
