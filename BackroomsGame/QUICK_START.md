# 快速开始指南

## 5分钟快速体验

### 第一步：打开项目

1. 使用 Unity Hub 打开 `BackroomsGame` 文件夹
2. 等待资源导入完成（首次约2-5分钟）
3. 确认控制台无错误信息

### 第二步：创建测试场景

1. 右键 `Assets/Scenes` 文件夹
2. 选择 Create > Scene
3. 命名为 `TestScene`
4. 双击打开场景

### 第三步：添加基本物体

#### 创建玩家

```
1. GameObject > Create Empty
2. 命名为 "Player"
3. 添加组件：
   - Character Controller
   - First Person Controller (拖入脚本)
   - Player Input (添加组件，选择 PlayerInputActions)
   
4. 创建子物体 Camera：
   GameObject > Camera
   Position: (0, 1.6, 0)
   
5. 创建子物体 Flashlight：
   在 Camera 下创建 Light
   Type: Spot
   Range: 15
   Spot Angle: 60
```

#### 创建迷宫生成器

```
1. GameObject > Create Empty
2. 命名为 "MazeGenerator"
3. 添加组件：MazeGenerator (拖入脚本)
4. 配置：
   - Maze Width: 10
   - Maze Height: 10
   - Cell Size: 4
   
5. 创建预制体引用（简单测试）：
   - 创建 Cube 作为墙壁预制体
   - 创建 Plane 作为地板预制体
   - 创建 Cube 作为天花板预制体
```

#### 创建游戏管理器

```
1. GameObject > Create Empty
2. 命名为 "GameManager"
3. 添加组件：GameManager (拖入脚本)
```

### 第四步：运行测试

1. 点击 Play 按钮
2. 使用 WASD 移动
3. 鼠标控制视角
4. Shift 奔跑
5. 按 F 切换手电筒（如已配置）

---

## 30分钟完整设置

### 创建预制体

#### 1. 墙壁预制体

```
1. GameObject > 3D Object > Cube
2. 命名为 "Wall"
3. Scale: (1, 1, 1)
4. 添加材质（可选）
5. 拖到 Assets/Prefabs/ 保存
6. 删除场景中的物体
```

#### 2. 地板预制体

```
1. GameObject > 3D Object > Plane
2. 命名为 "Floor"
3. Scale: (1, 1, 1)
4. 添加材质（可选）
5. 拖到 Assets/Prefabs/ 保存
6. 删除场景中的物体
```

#### 3. 天花板预制体

```
1. GameObject > 3D Object > Plane
2. 命名为 "Ceiling"
3. Scale: (1, 1, 1)
4. Rotation: (180, 0, 0)
5. 添加材质（可选）
6. 拖到 Assets/Prefabs/ 保存
7. 删除场景中的物体
```

### 配置迷宫生成器

选择场景中的 MazeGenerator：

```
Wall Prefab: 拖入 Wall 预制体
Floor Prefab: 拖入 Floor 预制体
Ceiling Prefab: 拖入 Ceiling 预制体
Maze Width: 15
Maze Height: 15
Cell Size: 4
Wall Height: 3
```

### 烘焙导航网格

```
1. 运行游戏生成迷宫
2. 暂停游戏
3. Window > AI > Navigation
4. 选择所有地板物体
5. 设置为 Navigation Static
6. 点击 Bake
7. 等待烘焙完成
8. 停止游戏
```

### 添加敌人

#### 创建追踪者

```
1. GameObject > 3D Object > Capsule
2. 命名为 "Stalker"
3. 添加组件：
   - Nav Mesh Agent
   - Stalker Entity (拖入脚本)
   - Audio Source
   
4. 配置 Stalker Entity：
   - Detection Range: 15
   - Attack Range: 2
   - Chase Speed: 5
   
5. 保存为预制体
6. 放置在迷宫中
```

### 添加物品

#### 创建钥匙

```
1. GameObject > 3D Object > Sphere
2. 命名为 "KeyCard"
3. Scale: (0.2, 0.2, 0.2)
4. 添加组件：
   - Sphere Collider (Is Trigger: True)
   - Pickup Item (拖入脚本)
   
5. 创建 ItemData：
   Assets > Create > Game > Item Data
   命名为 "KeyCardData"
   Item Type: Key
   
6. 配置 Pickup Item：
   Item Data: KeyCardData
   Rotate Item: True
   
7. 保存为预制体
8. 放置在迷宫中
```

### 创建UI

#### 创建HUD

```
1. GameObject > UI > Canvas
2. Canvas Scaler: Scale With Screen Size
3. 创建以下UI元素：
   
   Panel (背景)
   ├── Stamina Bar (Slider)
   ├── Sanity Bar (Slider)
   ├── Battery Bar (Slider)
   └── Keys Text (Text)
   
4. 添加 UIManager 脚本到 Canvas
5. 配置引用
```

---

## 常见问题解决

### 问题：玩家穿过墙壁

**解决方案**：
1. 检查 Player 是否有 Character Controller
2. 检查墙壁是否有 Collider
3. 检查 Physics 碰撞矩阵

### 问题：敌人不移动

**解决方案**：
1. 烘焙 NavMesh
2. 检查 NavMeshAgent 是否正确配置
3. 确保敌人在 NavMesh 上

### 问题：手电筒不亮

**解决方案**：
1. 检查 FlashlightController 引用
2. 检查 Light 组件是否正确
3. 按 F 键切换

### 问题：物品无法拾取

**解决方案**：
1. 检查 Collider 是否为 Trigger
2. 检查玩家标签是否为 "Player"
3. 检查 PickupItem 脚本配置

---

## 下一步

完成快速开始后，建议：

1. 📖 阅读 `DEVELOPER_GUIDE.md` 了解详细系统
2. 🎮 参考 `CREATION_GUIDE.md` 创建完整内容
3. 🔧 根据需求调整参数和配置
4. 🎨 添加自定义模型、音效和材质
5. 🚀 构建并分享你的游戏！

---

## 获取帮助

- 查看 `README.md` 了解项目概况
- 查看 `DEVELOPER_GUIDE.md` 了解开发细节
- 查看 `CREATION_GUIDE.md` 学习制作流程
- 查看 Unity 官方文档: https://docs.unity3d.com/

祝你开发顺利！🎮
