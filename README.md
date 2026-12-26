<div align="center">

# 星坞 · Xingwu

**把音乐、文件和灵感，收进屏幕顶部的小胶囊。**

Windows 11 桌面工具箱：状态胶囊 · 音乐控制 · 文件中转 · 随手记 · 剪贴板历史 · 截图贴图

[![下载：Windows x64 压缩包](https://img.shields.io/badge/download-Windows%20x64%20ZIP-2ea44f?style=flat-square)](https://github.com/2537688785-crypto/Xingwu/releases/download/v7.4.0-preview.1/Xingwu-7.4.0-preview.1-win-x64.zip)
[![Windows build](https://github.com/2537688785-crypto/Xingwu/actions/workflows/windows.yml/badge.svg?branch=main)](https://github.com/2537688785-crypto/Xingwu/actions/workflows/windows.yml)
[![版本：7.4.0-preview.1](https://img.shields.io/badge/version-7.4.0--preview.1-7c6cff?style=flat-square)](CHANGELOG.md)
[![平台：Windows 11 x64](https://img.shields.io/badge/platform-Windows%2011%20x64-0078D4?style=flat-square)](#兼容性与已知限制)
[![C# / WinForms](https://img.shields.io/badge/stack-C%23%20%2F%20WinForms-512BD4?style=flat-square)](#快速开始)
[![许可证：MIT](https://img.shields.io/badge/license-MIT-3fb950?style=flat-square)](LICENSE)

[简体中文](README.md) · [English](README.en.md) · [使用说明](docs/USAGE.md) · [隐私说明](PRIVACY.md) · [更新记录](CHANGELOG.md) · [参与贡献](CONTRIBUTING.md)

<img src="docs/Flow.gif" width="720" alt="星坞状态胶囊的渐变流光效果，网速与 CPU 为模拟数据">

<sub>状态胶囊 · 渐变流光效果（网速与 CPU 为演示数据）</sub>

</div>

> [!NOTE]
> **7.4.0-preview.1 是预发布版。** 可前往 [Releases](https://github.com/2537688785-crypto/Xingwu/releases/tag/v7.4.0-preview.1) 下载 Windows x64 压缩包，解压后即可运行。界面仅支持简体中文，预发布版不检查更新。

## 功能一览

- **状态胶囊**：常驻屏幕顶部，查看正在播放的音乐、CPU 与网速等系统状态和耳机电量。鼠标悬停展开音乐控制栏，文字可选渐变流光、静态柔光或关闭。
- **文件中转**：把文件或文件夹拖入列表，一键复制所选文件，再到目标位置粘贴。只暂存路径，不移动原文件。
- **随手记**：自动保存的便签，可一键复制全文或插入当前时间。
- **剪贴板历史**：默认关闭，按需开启。支持文字与图片记录、敏感内容过滤、应用排除，以及可选的本地加密保留。
- **截图贴图**：按 `Ctrl + Alt + S` 框选屏幕区域，把参考截图钉在桌面上。可拖动、复制或保存，双击即可关闭。
- **常用入口**：在主窗口一键打开桌面、我的文档、计算器、记事本、画图和任务管理器。

<p align="center">
  <img src="docs/Dark.png" width="820" alt="星坞主窗口（深色主题）：顶部是状态胶囊、剪贴板、截图贴图入口，下方是文件中转和随手记">
  <br>
  <sub>星坞主窗口 · 深色主题</sub>
</p>

<p align="center">
  <img src="docs/Blue62.png" width="420" alt="展开后的状态胶囊音乐控制栏，曲目为演示数据">
  <br>
  <sub>展开状态胶囊 · 音乐控制栏（曲目为演示数据）</sub>
</p>

## 快速开始

### 下载运行

前往 [Releases 页面](https://github.com/2537688785-crypto/Xingwu/releases/tag/v7.4.0-preview.1) 下载 **Xingwu-7.4.0-preview.1-win-x64.zip**，解压后双击 **星坞.exe**，无需安装或自行编译。

这个预览版尚未进行代码签名；可用 [SHA256SUMS.txt](https://github.com/2537688785-crypto/Xingwu/releases/download/v7.4.0-preview.1/SHA256SUMS.txt) 核对压缩包的 SHA-256 值。启动前请退出正在运行的旧版；若旧版启用过登录启动，建议先在旧版中关闭，待新版启动后再启用。

启动后，点击屏幕顶部的状态胶囊即可打开主面板；右键胶囊可打开耳机检查与本地 LRC 歌词菜单。

### 从源码运行

**环境要求**：64 位 Windows 11；使用系统自带的 .NET Framework 4.x 编译器和 Windows Runtime 组件，无需下载第三方依赖。

在 PowerShell 中执行：

```powershell
git clone https://github.com/2537688785-crypto/Xingwu.git
cd Xingwu
.\build.ps1
.\build\星坞.exe
```

也可以下载源码压缩包解压，在仓库根目录运行后两行命令。

### 默认快捷键

| 快捷键 | 功能 |
| --- | --- |
| `Ctrl + Alt + J` | 呼出或隐藏主窗口 |
| `Ctrl + Alt + V` | 打开剪贴板历史 |
| `Ctrl + Alt + S` | 框选屏幕区域并贴图 |
| `Esc` | 收起面板或取消框选 |

全局快捷键不可用时，可通过托盘菜单操作；也可以在设置中更换 `Ctrl + Alt` 后面的字母。更多设置与使用细节见 [使用说明](docs/USAGE.md)。

## 隐私与数据

- **剪贴板默认不记录。** 主动开启后才开始记录；不启用跨重启保留时，历史仅存在于内存中。
- 开启跨重启保留后，历史使用 Windows DPAPI 按当前用户加密，可选保留 1、7 或 30 天。同一 Windows 账户下的其他程序仍可能访问这些记录，请勿将其用于密码管理。
- 过滤规则会跳过部分密码、验证码等敏感内容，但无法识别所有秘密；处理敏感信息前请先暂停记录。便签以明文保存在本机，不适合存放凭据。
- 当前源码没有内置遥测或自动更新，也不会自动上传蓝牙广播数据。提交问题或分享截图时，请遮挡便签、文件路径、设备信息与剪贴板内容。

完整的开关、数据路径与清理方式见 [隐私说明](PRIVACY.md)。

## 兼容性与已知限制

- **系统**：面向 64 位 Windows 11，界面仅有简体中文。尚未全面验证多显示器混合缩放、睡眠恢复和不同 Windows 版本。
- **播放信息**：默认识别酷狗、QQ 音乐、网易云音乐、Spotify、Apple Music 等常见播放器，忽略浏览器与未识别播放器；可在设置中改为仅识别酷狗音乐或使用旧版的“所有系统声音”模式。播放来源筛选只影响胶囊显示，不会修改系统音量；分应用音量取自默认输出设备。播放器需提供媒体信息才能显示曲名、封面与进度，系统未授权访问媒体会话或应用音量时也可能无法显示。歌词只读取用户主动选择的本地 LRC 文件。
- **耳机电量（实验性）**：仅针对默认名称含 AirPods Max 的设备尝试适配，广播解析针对产品编号 202D。带 `≈` 的数值为估算；附近有多台同型号耳机时无法保证读数归属，充电标志仍需验证。权限、蓝牙适配器与媒体应用均可能影响结果。
- 本项目独立开发，与 Apple 无隶属关系。

## 参与贡献

欢迎提交 Issue 和 Pull Request。反馈问题时请写明版本、Windows 版本、屏幕缩放比例、复现步骤与预期结果；音乐相关问题请补充播放器名称和“播放显示来源”选项。请用虚构样例替换私人内容，并遮挡截图中的路径、设备名、便签和剪贴板内容。

开发和本地验证流程见 [参与开发](CONTRIBUTING.md)。冒烟测试会尝试读取本机媒体与蓝牙状态、短暂注册全局快捷键，并用模拟数据生成界面预览。测试前请退出其它星坞实例；部分硬件探测失败仅输出诊断，退出码为 0 不代表硬件功能全部通过。

## 许可

[MIT](LICENSE) © 2026 Xingwu contributors

发布副本时请保留版权和许可声明。
