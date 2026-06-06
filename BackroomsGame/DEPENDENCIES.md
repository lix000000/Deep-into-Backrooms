# 📦 依赖清单与安装指南

## 必需组件

### 1. Unity引擎
- **Unity Hub** (启动器)
- **Unity 2021.3 LTS** 或更高版本
- **必需模块**：Windows Build Support (IL2CPP)

### 2. Unity Package Manager 包
- ✅ TextMesh Pro (UI文本渲染)
- ✅ Input System (新版输入系统)
- ⚠️ Universal Render Pipeline (URP) - 已包含在Unity中

### 3. 可选但推荐的包
- ProBuilder (快速建模工具)
- Post Processing (后处理效果)
- Cinemachine (高级相机系统)

---

## 一键安装方案

### 方案A：使用我准备好的配置文件

**我已经为你创建了自动配置文件：**
- `Packages/manifest.json` - Unity会自动下载所需的包

**步骤：**
1. 打开项目时，Unity会自动读取配置文件
2. 自动下载并安装所有必需的包
3. 无需手动操作

### 方案B：手动安装（如果方案A失败）

见下方的详细步骤。

---

## 详细安装步骤

### 步骤1：安装Unity Hub

**Windows系统：**

方法1：官网下载（推荐）
```
1. 访问：https://unity.com/download
2. 下载 Unity Hub
3. 双击安装文件
4. 按照向导完成安装
```

方法2：使用包管理器（可选）
```powershell
# 使用 Chocolatey
choco install unityhub

# 使用 Scoop
scoop install unityhub
```

### 步骤2：安装Unity编辑器

**通过Unity Hub安装：**

1. 打开 Unity Hub
2. 点击左侧 **Installs**
3. 点击 **Install Editor**
4. 选择 **Unity 2021.3 LTS**（长期支持版本）
5. 勾选模块：
   ```
   ✅ Windows Build Support (IL2CPP)
   ✅ Visual Studio (如果没有IDE)
   ✅ Documentation (可选)
   ```
6. 点击 **Install**
7. 等待下载完成（约5-10GB，取决于网速）

**下载大小：**
- Unity编辑器：约3GB
- Windows模块：约1GB
- Visual Studio：约2GB（如果选择安装）

### 步骤3：打开项目

1. 打开 Unity Hub
2. 点击 **Open** 或 **Add**
3. 浏览到 `BackroomsGame` 文件夹
4. 选择并确认
5. Unity会自动识别项目配置
6. 首次打开会自动下载并安装配置的包（2-5分钟）

---

## 自动安装Unity包

### 使用准备好的manifest.json

**我已经创建了 `Packages/manifest.json` 文件**，包含以下包：

```json
{
  "dependencies": {
    "com.unity.textmeshpro": "3.0.6",
    "com.unity.inputsystem": "1.4.4",
    "com.unity.render-pipelines.universal": "12.1.8",
    "com.unity.probuilder": "5.0.6",
    "com.unity.postprocessing": "3.2.2"
  }
}
```

**Unity会自动：**
- 识别这些包
- 从Unity服务器下载
- 安装到项目中
- 解决依赖关系

**无需手动操作！**

---

## 手动安装Unity包（备用）

如果自动安装失败，可以手动安装：

### 方法1：Package Manager界面

1. 打开Unity项目
2. 菜单栏：`Window → Package Manager`
3. 点击左上角 `+` 号
4. 选择 `Add package by name...`
5. 逐个输入包名：

**TextMesh Pro：**
```
Package name: com.unity.textmeshpro
Version: 3.0.6 (或留空使用最新版)
```

**Input System：**
```
Package name: com.unity.inputsystem
Version: 1.4.4 (或留空使用最新版)
```

**Universal Render Pipeline：**
```
Package name: com.unity.render-pipelines.universal
Version: 12.1.8 (或留空使用最新版)
```

### 方法2：从列表安装

**内置包（无需下载）：**

1. `Package Manager` → `Packages: Unity Registry`
2. 搜索并安装：

**TextMesh Pro：**
```
搜索: TextMesh Pro
点击: Install
完成后会弹出TMP Importer，点击: Import TMP Essentials
```

**Input System：**
```
搜索: Input System
点击: Install
安装后提示重启Unity，点击: Yes
```

**Universal Render Pipeline：**
```
搜索: Universal RP
点击: Install
```

**可选包：**

**ProBuilder：**
```
搜索: ProBuilder
点击: Install
```

**Post Processing：**
```
搜索: Post Processing
点击: Install
```

---

## 网络问题解决

### 如果下载速度很慢或失败

**原因：** Unity服务器在国外，国内访问可能较慢

**解决方案：**

#### 1. 使用Unity镜像源（推荐）

在 `Packages/manifest.json` 中添加：

```json
{
  "scopedRegistries": [
    {
      "name": "Unity China",
      "url": "https://packages.unity.cn",
      "scopes": [
        "com.unity"
      ]
    }
  ],
  "dependencies": {
    ...
  }
}
```

我已经在配置文件中添加了这个设置！

#### 2. 使用VPN

如果有VPN，开启后重新打开Unity项目

#### 3. 离线安装

**下载离线包：**

1. 访问 Unity下载站：https://unity.com/download
2. 下载离线包
3. 解压到项目 `Packages` 文件夹

---

## 验证安装

### 检查包是否安装成功

1. 打开Unity项目
2. `Window → Package Manager`
3. 查看列表中的包状态：
   ```
   ✅ TextMesh Pro - Installed
   ✅ Input System - Installed
   ✅ Universal RP - Installed
   ```

### 检查项目是否正常

打开Unity控制台，应该看到：
```
✅ No compilation errors
✅ All scripts loaded successfully
```

如果有错误，查看错误信息并根据提示解决。

---

## 常见问题

### 问题1：Package Manager找不到包

**解决：**
- 切换到 `Unity Registry` 标签
- 点击刷新按钮
- 检查网络连接

### 问题2：下载速度很慢

**解决：**
- 使用我配置的中国镜像源
- 或使用VPN
- 或离线安装

### 问题3：版本冲突

**解决：**
- 使用manifest.json中指定的版本
- 或删除版本号，让Unity自动选择最新版

### 问题4：依赖冲突

**解决：**
- 删除 `Library` 文件夹
- 重新打开项目
- Unity会重新解析依赖

---

## 安装时间估算

| 步骤 | 时间 | 网络需求 |
|------|------|----------|
| 下载Unity Hub | 2-5分钟 | ~100MB |
| 下载Unity编辑器 | 10-30分钟 | ~5GB |
| 打开项目并下载包 | 5-15分钟 | ~500MB |
| **总计** | **20-50分钟** | **~5.6GB** |

**注意：** 时间取决于网络速度

---

## 最小安装方案（快速体验）

如果只是想快速体验，可以只安装必需组件：

**必需：**
1. Unity Hub + Unity 2021.3 LTS
2. TextMesh Pro
3. Input System

**可选：**
- ProBuilder
- Post Processing
- Cinemachine

**这样只需下载约4GB，节省时间。**

---

## 离线安装指南

### 准备离线包

**如果需要在无网络环境下使用：**

1. 在有网络的电脑上：
   - 创建空Unity项目
   - 安装所有需要的包
   - 复制 `Packages` 文件夹

2. 在目标电脑上：
   - 粘贴 `Packages` 文件夹到项目
   - 打开Unity项目
   - 无需下载，直接使用

---

## 总结

### 最简单的方法

**只需3步：**

1. **安装Unity Hub和Unity编辑器**
   - 下载Unity Hub
   - 通过Unity Hub安装Unity 2021.3 LTS

2. **打开项目**
   - Unity会自动读取 `manifest.json`
   - 自动下载并安装所有包

3. **运行自动配置工具**
   - `Tools → Backrooms Setup → Complete Setup`

**就这么简单！**

---

## 下载链接汇总

### 官方下载
- Unity Hub: https://unity.com/download
- Unity编辑器: https://unity.com/releases/editor/archive
- Unity文档: https://docs.unity3d.com/

### 中国镜像（更快）
- Unity中国: https://unity.cn/
- 包镜像: 已在manifest.json中配置

### 学习资源
- Unity Learn: https://learn.unity.com/
- Unity Manual: https://docs.unity3d.com/Manual/

---

## 需要帮助？

如果安装过程中遇到问题：

1. 检查网络连接
2. 查看Unity控制台的错误信息
3. 参考 `AUTO_SETUP_GUIDE.md`
4. 查看 `IMPLEMENTATION_ROADMAP.md`

祝安装顺利！🎮
