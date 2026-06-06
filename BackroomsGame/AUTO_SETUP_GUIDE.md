# 🚀 自动配置指南

## 快速开始（5分钟内运行游戏）

### 步骤1：安装Unity和打开项目

1. 安装 Unity Hub：https://unity.com/download
2. 安装 **Unity 2021.3 LTS** 或更高版本
3. 打开 Unity Hub → Open → 选择 `BackroomsGame` 文件夹
4. 等待项目导入（首次需要3-5分钟）

### 步骤2：安装必要的Package

打开 `Window → Package Manager`，安装：

**必须安装：**
- ✅ **TextMesh Pro**（搜索安装）
- ✅ **Input System**（搜索安装，安装后重启Unity）

**可选：**
- ProBuilder
- Post Processing

### 步骤3：运行自动配置工具

**在Unity菜单栏：**

```
Tools → Backrooms Setup → 1. Complete Setup (All Steps)
```

这将自动完成：
- ✅ 配置Tags和Layers
- ✅ 设置物理碰撞矩阵
- ✅ 创建Input Actions文件
- ✅ 生成所有材质
- ✅ 创建所有预制体（墙壁、地板、物品、敌人）

### 步骤4：创建测试场景

**重启Unity后：**

```
Tools → Backrooms Setup → Create Test Scene
```

这将创建一个包含：
- ✅ 地面和墙壁
- ✅ 完整配置的玩家
- ✅ GameManager
- ✅ UI系统

### 步骤5：配置Player Input

1. 在Hierarchy中选择 `Player` 物体
2. 在Inspector中找到 `Player Input` 组件
3. 点击 `Actions` 字段右侧的圆圈图标
4. 选择 `PlayerInputActions`
5. 确认 `Default Map` 为 `Player`
6. Behavior 选择 `Invoke Unity Events`

**配置事件绑定：**
- 展开 `Events` → `Player`
- 点击每个事件右侧的 `+` 号
- 拖入 Player 物体到对象字段
- 选择对应的函数：
  - `Move` → `FirstPersonController.OnMove`
  - `Look` → `FirstPersonController.OnLook`
  - `Run` → `FirstPersonController.OnRun`
  - `Crouch` → `FirstPersonController.OnCrouch`
  - `Flashlight` → `FirstPersonController.OnFlashlight`
  - `Interact` → `FirstPersonController.OnInteract`

### 步骤6：运行游戏！

点击 Play 按钮，测试：

✅ **基础控制**
- WASD - 移动
- 鼠标 - 视角
- Shift - 奔跑
- F - 手电筒

✅ **系统检查**
- 体力条（左下角）- 奔跑时消耗
- 电量条 - 手电筒开启时消耗
- 理智条 - 在黑暗中消耗

---

## 完整游戏场景配置

### 创建程序化迷宫场景

```
Tools → Backrooms Setup → Create Gameplay Scene
```

### 配置迷宫生成器

1. 在Hierarchy中选择 `MazeGenerator`
2. 在Inspector中找到 `MazeGenerator` 脚本
3. 配置预制体引用：
   - `Wall Prefab` → 拖入 `Assets/Prefabs/Wall`
   - `Floor Prefab` → 拖入 `Assets/Prefabs/Floor`
   - `Ceiling Prefab` → 拖入 `Assets/Prefabs/Ceiling`
4. 配置参数：
   ```
   Maze Width: 10
   Maze Height: 10
   Cell Size: 4
   Wall Height: 3
   ```

### 烘焙NavMesh（让敌人能移动）

1. 运行游戏，迷宫自动生成
2. **暂停游戏**（不要停止）
3. 打开 `Window → AI → Navigation`
4. 在Hierarchy中搜索 `Floor`，选择所有地板
5. 在Inspector中勾选 `Navigation Static`
6. 在Navigation窗口点击 `Bake`
7. 等待烘焙完成（蓝色区域 = 可行走）
8. 停止游戏

### 添加敌人

1. 从 `Assets/Prefabs/Enemies` 拖入敌人预制体
2. 放置在迷宫中
3. 配置敌人的参数（可选）

### 添加物品

1. 从 `Assets/Prefabs/Items` 拖入物品
2. 放置在迷宫中

---

## 常见问题解决

### ❌ 脚本编译错误

**原因**：缺少Package

**解决**：
1. 确保安装了 TextMesh Pro 和 Input System
2. 重启Unity
3. 检查控制台错误信息

### ❌ 玩家无法移动

**原因**：Player Input未正确配置

**解决**：
1. 选择Player物体
2. 检查 Player Input → Actions 是否已设置
3. 检查事件是否正确绑定
4. 确保 PlayerInputActions 已生成C#类

### ❌ 手电筒不亮

**原因**：引用未配置

**解决**：
1. 选择Player物体
2. 找到 FlashlightController 脚本
3. 确认 `Flashlight Light` 字段已拖入Flashlight子物体
4. 按 F 键测试

### ❌ 敌人不移动

**原因**：NavMesh未烘焙

**解决**：
1. 烘焙NavMesh（见上文）
2. 确保敌人在蓝色可行走区域内
3. 检查 NavMeshAgent 组件配置

### ❌ 物品无法拾取

**原因**：缺少必要的组件或配置

**解决**：
1. 确认物品有 Collider（Is Trigger = true）
2. 确认有 PickupItem 脚本
3. 确认玩家标签为 "Player"

---

## 手动配置步骤（如果自动工具失败）

### 配置Tags

```
Edit → Project Settings → Tags and Layers → Tags

添加：
- Player
- Enemy
- Interactable
- Item
- Ground
- Wall
- Door
- Switch
- ExitZone
```

### 配置Layers

```
Edit → Project Settings → Tags and Layers → Layers

Layer 8: Player
Layer 9: Enemy
Layer 10: Interactable
Layer 11: Ground
Layer 12: Wall
```

### 创建Input Actions

```
1. Assets/Scripts/Player → 右键 → Create → Input Actions
2. 命名为 PlayerInputActions
3. 双击打开编辑器
4. 创建Action Map: Player
5. 添加Actions: Move, Look, Run, Crouch, Flashlight, Interact, Inventory
6. 配置按键绑定
7. 点击 Generate C# Class
```

---

## 文件清单

### 自动生成的文件

**材质** (`Assets/Materials/`)
- WallMaterial.mat
- FloorMaterial.mat
- CeilingMaterial.mat
- KeyMaterial.mat
- BatteryMaterial.mat
- EnemyMaterial.mat

**预制体** (`Assets/Prefabs/`)
- Wall.prefab
- Floor.prefab
- Ceiling.prefab
- Items/KeyCard.prefab
- Items/Battery.prefab
- Enemies/Stalker.prefab
- Enemies/Wanderer.prefab
- Enemies/Ambusher.prefab

**输入配置**
- Assets/Scripts/Player/PlayerInputActions.inputactions
- Assets/Scripts/Player/PlayerInputActions.cs（自动生成）

**场景**
- Assets/Scenes/TestScene.unity
- Assets/Scenes/Gameplay.unity（可选）

---

## 下一步

完成基础配置后：

1. ✅ **测试基础功能** - 移动、手电筒、体力系统
2. 🎨 **改进视觉效果** - 更好的材质、光照、后处理
3. 🎵 **添加音效** - 背景音乐、环境音、敌人音效
4. 🎮 **添加游戏内容** - 更多敌人、物品、谜题
5. ⚡ **优化性能** - 对象池、LOD、遮挡剔除
6. 🚀 **打包发布** - Build Settings → Build

---

## 时间估算

| 步骤 | 时间 |
|------|------|
| 安装Unity和Packages | 15分钟 |
| 运行自动配置 | 5分钟 |
| 配置Player Input | 10分钟 |
| 测试基础功能 | 10分钟 |
| **总计** | **40分钟** |

---

## 获取帮助

如果遇到问题：

1. 查看Unity控制台的错误信息
2. 检查所有脚本的引用是否正确
3. 确认所有必要的Package已安装
4. 查看 `IMPLEMENTATION_ROADMAP.md` 了解详细步骤

祝游戏开发顺利！🎮
