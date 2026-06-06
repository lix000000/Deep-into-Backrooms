#!/bin/bash

# 后室探索 - Web版启动器

echo "╔════════════════════════════════════════════════════════════╗"
echo "║         后室探索 - Web版快速启动                           ║"
echo "║    Backrooms Explorer - Web Version Launcher               ║"
echo "╚════════════════════════════════════════════════════════════╝"
echo ""

# 获取脚本所在目录
SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
GAME_FILE="$SCRIPT_DIR/index.html"

# 检查文件是否存在
if [ ! -f "$GAME_FILE" ]; then
    echo "[错误] 找不到游戏文件: index.html"
    exit 1
fi

echo "[信息] 正在启动游戏..."
echo ""

# 检测操作系统并打开浏览器
if [[ "$OSTYPE" == "darwin"* ]]; then
    # macOS
    open "$GAME_FILE"
elif [[ "$OSTYPE" == "linux-gnu"* ]]; then
    # Linux
    if command -v xdg-open &> /dev/null; then
        xdg-open "$GAME_FILE"
    elif command -v gnome-open &> /dev/null; then
        gnome-open "$GAME_FILE"
    else
        echo "[警告] 无法自动打开浏览器，请手动打开: $GAME_FILE"
        exit 1
    fi
else
    echo "[警告] 未知操作系统，请手动打开: $GAME_FILE"
    exit 1
fi

echo "[成功] 游戏已在浏览器中打开！"
echo ""
echo "操作指南："
echo "  - WASD: 移动"
echo "  - 鼠标: 视角"
echo "  - Shift: 奔跑"
echo "  - F: 手电筒"
echo "  - E: 交互"
echo "  - ESC: 暂停"
echo ""
echo "目标：收集3把钥匙，找到出口逃离！"
echo ""
