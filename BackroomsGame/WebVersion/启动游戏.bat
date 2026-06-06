@echo off
chcp 65001 >nul
title 后室探索 - Web版启动器
color 0A

echo.
echo ========================================================
echo          后室探索 - Web版快速启动
echo     Backrooms Explorer - Web Version Launcher
echo ========================================================
echo.

:: 获取脚本所在目录
set "script_dir=%~dp0"
set "game_file=%script_dir%index.html"

echo [检查] 正在检查游戏文件...

:: 检查游戏文件是否存在
if not exist "%game_file%" (
    echo.
    echo [错误] 找不到游戏文件！
    echo 文件路径: %game_file%
    echo.
    echo 请确保 index.html 文件与此脚本在同一目录下。
    echo.
    pause
    exit /b 1
)

echo [成功] 找到游戏文件
echo 路径: %game_file%
echo.

echo [启动] 正在打开游戏...
echo.

:: 方法1: 直接用默认浏览器打开（最可靠）
start "" "%game_file%"

:: 等待浏览器启动
timeout /t 2 /nobreak >nul

echo ========================================================
echo                   启动成功！
echo ========================================================
echo.
echo 游戏操作指南:
echo.
echo   移动控制:
echo     WASD      - 前后左右移动
echo     鼠标移动   - 控制视角
echo     左Shift   - 奔跑 (消耗体力)
echo.
echo   交互操作:
echo     F         - 切换手电筒
echo     E         - 拾取物品/交互
echo     ESC       - 暂停游戏
echo.
echo 游戏目标:
echo   1. 探索迷宫
echo   2. 收集 3 把钥匙 (金色物品)
echo   3. 找到出口 (橙色光效)
echo   4. 避开敌人，保持理智值
echo.
echo ========================================================
echo.

:: 提示信息
echo 如果浏览器没有自动打开，请手动打开:
echo "%game_file%"
echo.
echo 如果游戏画面不显示:
echo   1. 刷新页面 (F5)
echo   2. 使用 Chrome 或 Edge 浏览器
echo   3. 确保浏览器支持 WebGL
echo.
echo 按任意键退出此窗口...
pause >nul
