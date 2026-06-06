# 后室探索 (Backrooms Explorer)

一个基于后室（Backrooms）概念的恐怖探索游戏，支持 **Web浏览器** 和 **Unity引擎** 两种版本。

---

## 🚀 快速开始（推荐）

### ⚡ Web版 - 无需安装！

**立即游戏：**
```
双击打开：BackroomsGame/WebVersion/启动游戏.bat
```

**或直接打开：**
```
BackroomsGame/WebVersion/index.html
```

浏览器自动运行，无需下载Unity引擎！

---

## 📦 版本对比

| 特性 | Web版 | Unity版 |
|------|-------|---------|
| **安装要求** | ❌ 无需安装 | ✅ 需要Unity (~5.6GB) |
| **启动速度** | ⚡ 秒级 | 🐢 分钟级 |
| **运行方式** | 浏览器 | 本地应用 |
| **分享难度** | 📧 发送文件即可 | 📦 需要打包 |
| **功能完整性** | ⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ |
| **推荐人群** | 快速体验 | 完整开发 |

---

## 游戏特色

### 核心玩法
- **迷宫探索**：程序化生成的无限后室空间，每次游戏都是不同的迷宫布局
- **生存恐怖**：躲避实体怪物，管理有限的资源活下去
- **资源管理**：体力、理智值、手电筒电量等资源需要合理分配
- **解谜收集**：寻找钥匙，找到出口逃离后室

### 实体系统（Unity版完整实现）
- **追踪者 (The Stalker)**：感知玩家位置并持续追踪
- **徘徊者 (The Wanderer)**：在迷宫中随机游荡
- **埋伏者 (The Ambusher)**：埋伏在角落等待猎物
- **尖叫者 (The Screamer)**：尖叫吸引其他实体

### 资源系统
- **体力值**：奔跑消耗体力，静止恢复体力
- **理智值**：黑暗、怪物靠近会降低理智，过低会游戏结束
- **手电筒电量**：有限的光源，需要寻找电池补充
- **背包物品**：收集钥匙、电池等生存物品

---

## 🎮 游戏操作

### 基础控制
| 按键 | 功能 |
|------|------|
| WASD | 移动 |
| 鼠标 | 视角控制 |
| 左Shift | 奔跑（消耗体力） |
| E | 交互/拾取 |
| F | 切换手电筒 |
| ESC | 暂停菜单 |

### 游戏目标
- 收集 **3把钥匙**
- 避开 **敌人**
- 保持 **理智值**
- 找到 **出口** 逃离后室

---

## 技术实现

### Web版技术栈
- **Three.js** - 3D渲染引擎
- **原生JavaScript** - 游戏逻辑
- **HTML5 Canvas** - 渲染目标
- **CSS3** - UI界面

### Unity版技术栈
- Unity 2021.3 LTS 或更高版本
- C# 脚本编程
- Universal Render Pipeline (URP)
- NavMesh AI导航

### 核心系统
1. **程序化迷宫生成**：使用递归回溯算法生成迷宫
2. **第一人称控制器**：自定义移动、视角、交互系统
3. **AI 行为树**：基于状态机的实体AI系统
4. **资源管理系统**：全局游戏状态管理
5. **解谜系统**：模块化的谜题组件
6. **音效系统**：3D 空间音效和氛围音频

---

## 📁 项目结构

```
BackroomsGame/
├── WebVersion/              # ⭐ Web版游戏（推荐）
│   ├── index.html          # 完整游戏（单文件）
│   ├── 启动游戏.bat        # Windows快速启动
│   ├── 启动游戏.sh         # Mac/Linux快速启动
│   └── README.md           # Web版说明
│
├── Assets/                  # Unity版资源
│   └── Scripts/            # 完整C#脚本
│       ├── Player/         # 玩家控制
│       ├── Enemy/          # 敌人AI
│       ├── Level/          # 迷宫生成
│       └── Systems/        # 游戏系统
│
├── Packages/               # Unity包配置
├── Editor/                 # Unity编辑器工具
│
├── README.md               # 本文件
├── AUTO_SETUP_GUIDE.md     # 自动配置指南
├── DEPENDENCIES.md         # 依赖说明
└── IMPLEMENTATION_ROADMAP.md
```

---

## 安装说明

### Web版（推荐）
**无需安装！** 直接打开 `WebVersion/index.html` 即可游戏。

### Unity版

#### 系统要求
- Windows 10/11 64位
- Unity Hub + Unity 2021.3 LTS（约5.6GB）
- 8GB RAM 或以上

#### 自动安装
```
1. 双击运行 Install.bat
2. 安装Unity Hub和编辑器
3. 打开BackroomsGame项目
4. Tools → Backrooms Setup → Complete Setup
```

#### 手动安装
详见 `AUTO_SETUP_GUIDE.md`

---

## 开发计划

### 第一阶段 - 核心原型 ✓
- [x] 项目结构搭建
- [x] Web版完整实现
- [x] Unity脚本框架
- [x] 自动配置工具

### 第二阶段 - 系统完善
- [ ] 完整资源管理系统
- [ ] 多种实体类型
- [ ] 解谜系统
- [ ] UI 界面

### 第三阶段 - 内容填充
- [ ] 音效和音乐
- [ ] 视觉效果
- [ ] 关卡设计
- [ ] 剧情元素

### 第四阶段 - 优化发布
- [ ] 性能优化
- [ ] Bug 修复
- [ ] 打包发布

---

## 📚 文档导航

### 用户文档
- `WebVersion/README.md` - Web版完整说明
- `AUTO_SETUP_GUIDE.md` - 自动配置指南

### 开发文档
- `IMPLEMENTATION_ROADMAP.md` - 实施路线图
- `DEVELOPER_GUIDE.md` - 开发者指南
- `CREATION_GUIDE.md` - 制作教程
- `DEPENDENCIES.md` - 依赖说明

---

## 常见问题

### Web版
**Q: 画面不显示？**
- 刷新页面，使用Chrome浏览器

**Q: 无法移动？**
- 点击游戏画面获取焦点

### Unity版
**Q: 脚本编译错误？**
- 安装TextMesh Pro和Input System

**Q: 玩家无法移动？**
- 配置Player Input组件

---

## 开源协议

本项目仅供学习和研究使用。

## 贡献指南

欢迎提交 Issue 和 Pull Request 来改进项目。

---

## 🎉 开始游戏

### 最快方式（推荐）
```
双击打开：BackroomsGame/WebVersion/启动游戏.bat
```

**祝游戏愉快！探索后室，逃离噩梦！🎮**
