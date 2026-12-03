<div align="center">

<img src="docs/branding/peekjet.png" alt="PeekJet" width="72" height="72">

# PeekJet · 闪览

**预览多个 VS Code 项目，点击即可切换。**

[![Release](https://img.shields.io/github/v/release/haochen12/PeekJet)](https://github.com/haochen12/PeekJet/releases/latest)
[![Windows build](https://github.com/haochen12/PeekJet/actions/workflows/build.yml/badge.svg)](https://github.com/haochen12/PeekJet/actions/workflows/build.yml)
[![MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

**[下载 Windows 版](https://github.com/haochen12/PeekJet/releases/latest)** · [English](README.en.md) · [反馈问题](https://github.com/haochen12/PeekJet/issues)

</div>

## 核心功能

- **输入自动隐藏**：任何前台软件检测到键盘输入时，面板立即完全隐藏；停打约 1.2 秒后原位渐变恢复，避免遮挡编辑器、终端和其他输入界面。默认开启，可在菜单关闭。
- **鼠标穿透与渐亮**：闲置时半透明，鼠标操作传递给下方窗口；停稳后渐亮并允许选择，默认 150ms，可自定义为 50–2000ms。
- **多屏与四边停靠**：跟随当前 VS Code 或固定显示器，支持拖拽、跨屏移动和不同缩放比例，提示框随停靠边缘自适应定位。
- **实时工作区预览**：支持 VS Code / Insiders，显示项目名；通过系统事件实时同步窗口切换与最小化状态，当前窗口淡化，点击其他预览即可切换或恢复窗口。
- **项目名称模式**：从右键菜单切换为紧凑标签栏，省去预览画面；支持四边停靠和全部主题。
- **自动显示与隐藏**：多个窗口时常驻，切换后继续显示；只剩一个或全部关闭时自动隐藏。
- **主题与个性化**：四套主题及跟随系统，支持调整预览大小，设置自动保存。

## 开始使用

需要 **Windows 10 / 11、.NET Framework 4.8**，无需安装 VS Code 扩展。

1. 下载 `PeekJet-v版本号-windows.zip`，解压后运行 `PeekJet.exe`。
2. 打开至少两个 VS Code 窗口，预览面板会自动出现。
3. 鼠标停稳 **150ms**，面板渐亮后，点击项目预览即可切换。

## 常用操作

| 操作 | 用途 |
| --- | --- |
| 激活后拖动面板 | 移动到屏幕四边，支持跨屏 |
| 激活后滚轮 / 点击箭头 | 翻页，每页最多 10 个预览 |
| 点击最右侧按钮 | 最小化全部 VS Code 窗口 |
| 右键托盘 / 激活后的面板 | 设置主题、大小、显示器和激活时间，或退出 |
| `Ctrl + Alt + V` / 单击托盘 | 显示、隐藏或唤回面板 |

## 显示模式

PeekJet 提供两种显示模式，可在右键菜单的 **显示模式** 中即时切换。

### 实时预览模式

显示 VS Code 窗口的实时缩略图和项目名称。当前窗口会淡化，点击其他预览即可切换或恢复窗口。

![实时预览模式：暖砂琥珀主题](docs/themes/ember.png)

### 项目名称模式

不需要缩略图时，切换到紧凑的项目标签栏：上下停靠时横向排列，左右停靠时竖向排列。当前项目置灰，悬停渐亮，点击名称即可切换窗口。该模式不创建 DWM 缩略图，标签宽度可单独调整并自动保存。

![项目名称模式：暖砂琥珀主题](docs/names/ember.png)

<details>
<summary>查看主题效果</summary>

![四套主题，使用内置示例工作区](docs/themes/gallery.png)

</details>

## 更多

[使用指南与常见问题](docs/USAGE.md) · [开发与构建](docs/DEVELOPMENT.md) · [参与贡献](CONTRIBUTING.md) · [更新日志](CHANGELOG.md)

README 对应 main 分支；已发布版本的功能以更新日志为准。

本地运行，无联网或遥测。[MIT 开源](LICENSE)，独立社区项目，非 Microsoft 官方产品。
