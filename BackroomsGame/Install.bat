@echo off
chcp 65001 >nul
title 后室游戏 - 一键安装工具

color 0A
echo.
echo ╔════════════════════════════════════════════════════════════╗
echo ║         后室探索游戏 - 自动安装工具 v1.0                   ║
echo ║    Backrooms Explorer - Auto Installation Tool             ║
echo ╚════════════════════════════════════════════════════════════╝
echo.

echo [步骤 1/5] 检查系统环境...
echo.

:: 检查是否已安装Unity Hub
where /q Unity Hub
if %errorlevel% equ 0 (
    echo [√] Unity Hub 已安装
    goto :check_unity
)

echo [!] 未检测到 Unity Hub
echo.
echo 请选择安装方式：
echo.
echo   [1] 自动下载并安装 Unity Hub（推荐）
echo   [2] 手动下载（打开浏览器）
echo   [3] 我已经安装了，跳过此步骤
echo.

set /p choice="请输入选项 (1/2/3): "

if "%choice%"=="1" goto :download_hub
if "%choice%"=="2" goto :manual_download
if "%choice%"=="3" goto :check_unity

:download_hub
echo.
echo [步骤 2/5] 正在下载 Unity Hub...
echo.

:: 使用 PowerShell 下载
powershell -Command "& {Invoke-WebRequest -Uri 'https://public-cdn.cloud.unity3d.com/hub/prod/UnityHubSetup.exe' -OutFile '%TEMP%\UnityHubSetup.exe'}"

if %errorlevel% neq 0 (
    echo [×] 下载失败，请手动下载
    pause
    goto :manual_download
)

echo [√] 下载完成
echo.
echo [步骤 3/5] 正在安装 Unity Hub...
echo.

:: 运行安装程序
start /wait %TEMP%\UnityHubSetup.exe

echo [√] Unity Hub 安装完成
goto :check_unity

:manual_download
echo.
echo [步骤 2/5] 打开浏览器下载...
echo.
start https://unity.com/download
echo.
echo 请完成下载和安装后，按任意键继续...
pause >nul

:check_unity
echo.
echo [步骤 4/5] 检查 Unity 编辑器...
echo.

:: 检查常见Unity安装路径
set "unity_paths=C:\Program Files\Unity\Hub\Editor;C:\Program Files (x86)\Unity\Hub\Editor;%LOCALAPPDATA%\Unity\Hub\Editor"

for %%p in (%unity_paths%) do (
    if exist "%%p" (
        echo [√] 检测到 Unity 编辑器安装目录: %%p
        goto :open_project
    )
)

echo [!] 未检测到 Unity 编辑器
echo.
echo 请在 Unity Hub 中安装 Unity 2021.3 LTS 或更高版本
echo.
echo 推荐配置：
echo   - 版本: Unity 2021.3 LTS
echo   - 模块: Windows Build Support (IL2CPP)
echo.
echo 安装完成后，按任意键继续...
pause >nul

:open_project
echo.
echo [步骤 5/5] 准备打开项目...
echo.

:: 获取当前目录
set "project_path=%~dp0BackroomsGame"
set "project_path=%project_path:~0,-1%"

echo 项目路径: %project_path%
echo.

:: 尝试打开Unity Hub
if exist "C:\Program Files\Unity Hub\Unity Hub.exe" (
    start "" "C:\Program Files\Unity Hub\Unity Hub.exe"
) else if exist "C:\Program Files (x86)\Unity Hub\Unity Hub.exe" (
    start "" "C:\Program Files (x86)\Unity Hub\Unity Hub.exe"
) else (
    start Unity Hub
)

echo.
echo ╔════════════════════════════════════════════════════════════╗
echo ║                    安装完成！                              ║
echo ╚════════════════════════════════════════════════════════════╝
echo.
echo 下一步操作：
echo.
echo   1. 在 Unity Hub 中点击 "Open" 或 "Add"
echo   2. 选择文件夹: %project_path%
echo   3. 等待 Unity 自动下载并安装所需的包
echo   4. 打开项目后，运行菜单：
echo      Tools → Backrooms Setup → 1. Complete Setup
echo.
echo 详细说明请查看: AUTO_SETUP_GUIDE.md
echo.
echo 如有问题请查看: DEPENDENCIES.md
echo.

pause
