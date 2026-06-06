#!/bin/bash

# 后室游戏 - 一键安装工具 (Mac/Linux)

echo "╔════════════════════════════════════════════════════════════╗"
echo "║         后室探索游戏 - 自动安装工具 v1.0                   ║"
echo "║    Backrooms Explorer - Auto Installation Tool             ║"
echo "╚════════════════════════════════════════════════════════════╝"
echo ""

# 检测操作系统
OS="$(uname)"
echo "[步骤 1/5] 检测系统环境: $OS"
echo ""

# 检查Unity Hub
check_unity_hub() {
    if [ "$OS" = "Darwin" ]; then
        # Mac
        if [ -d "/Applications/Unity Hub.app" ]; then
            echo "[√] Unity Hub 已安装"
            return 0
        fi
    else
        # Linux
        if command -v unity-hub &> /dev/null; then
            echo "[√] Unity Hub 已安装"
            return 0
        fi
    fi
    return 1
}

# 下载Unity Hub
download_hub() {
    echo "[步骤 2/5] 下载 Unity Hub..."
    echo ""

    if [ "$OS" = "Darwin" ]; then
        # Mac
        echo "正在下载 Unity Hub for Mac..."
        curl -L "https://public-cdn.cloud.unity3d.com/hub/prod/UnityHubSetup.dmg" -o "/tmp/UnityHubSetup.dmg"

        if [ $? -eq 0 ]; then
            echo "[√] 下载完成"
            echo "[步骤 3/5] 安装 Unity Hub..."
            open "/tmp/UnityHubSetup.dmg"
            echo "请完成安装后，按回车键继续..."
            read
        else
            echo "[×] 下载失败"
            manual_download
        fi
    else
        # Linux
        echo "Linux用户请使用包管理器安装或手动下载"
        manual_download
    fi
}

# 手动下载
manual_download() {
    echo ""
    echo "[步骤 2/5] 手动下载..."
    echo ""
    echo "请访问: https://unity.com/download"
    echo "下载并安装 Unity Hub"
    echo ""
    echo "完成后按回车键继续..."
    read
}

# 检查Unity编辑器
check_unity() {
    echo ""
    echo "[步骤 4/5] 检查 Unity 编辑器..."
    echo ""

    if [ "$OS" = "Darwin" ]; then
        if [ -d "/Applications/Unity/Hub/Editor" ]; then
            echo "[√] 检测到 Unity 编辑器"
            return 0
        fi
    fi

    echo "[!] 未检测到 Unity 编辑器"
    echo "请在 Unity Hub 中安装 Unity 2021.3 LTS"
    echo ""
    echo "推荐配置:"
    echo "  - 版本: Unity 2021.3 LTS"
    echo "  - 模块: Mac Build Support (IL2CPP)"
    echo ""
    echo "安装完成后，按回车键继续..."
    read
}

# 打开项目
open_project() {
    echo ""
    echo "[步骤 5/5] 准备打开项目..."
    echo ""

    PROJECT_PATH="$(cd "$(dirname "$0")/BackroomsGame" && pwd)"

    echo "项目路径: $PROJECT_PATH"
    echo ""

    # 打开Unity Hub
    if [ "$OS" = "Darwin" ]; then
        open "/Applications/Unity Hub.app"
    else
        unity-hub &>/dev/null &
    fi

    echo ""
    echo "╔════════════════════════════════════════════════════════════╗"
    echo "║                    安装完成！                              ║"
    echo "╚════════════════════════════════════════════════════════════╝"
    echo ""
    echo "下一步操作:"
    echo ""
    echo "  1. 在 Unity Hub 中点击 'Open' 或 'Add'"
    echo "  2. 选择文件夹: $PROJECT_PATH"
    echo "  3. 等待 Unity 自动下载并安装所需的包"
    echo "  4. 打开项目后，运行菜单:"
    echo "     Tools → Backrooms Setup → 1. Complete Setup"
    echo ""
    echo "详细说明请查看: AUTO_SETUP_GUIDE.md"
    echo ""
    echo "如有问题请查看: DEPENDENCIES.md"
    echo ""
}

# 主流程
if check_unity_hub; then
    :
else
    echo "[!] 未检测到 Unity Hub"
    echo ""
    echo "请选择:"
    echo "  [1] 自动下载并安装 Unity Hub"
    echo "  [2] 手动下载"
    echo "  [3] 我已经安装了，跳过"
    echo ""
    read -p "请输入选项 (1/2/3): " choice

    case $choice in
        1) download_hub ;;
        2) manual_download ;;
        3) ;;
    esac
fi

check_unity
open_project
