<div align="center">

<img src="assets/AppIcon.png" alt="电子木鱼 Logo" width="120" />

# 电子木鱼 (Wooden-Fish)

一款基于 **WinUI 3 + Windows App SDK** 开发的现代化 Windows 电子木鱼桌面应用。

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE.txt)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6.svg)](https://learn.microsoft.com/windows/apps/winui/)
[![.NET](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![WinUI 3](https://img.shields.io/badge/UI-WinUI%203-0078D6.svg)](https://learn.microsoft.com/windows/apps/winui/winui3/)

<br />

<img src="assets/showcase.png" alt="电子木鱼应用截图" width="800" />

*敲一下木鱼，积一点功德。*

</div>

---

## ✨ 功能特性

- **自然敲击体验**：支持点击木鱼触发缩放回弹动画与「功德 +1」飘浮特效。
- **连敲音效池**：基于 `MediaPlayer` 预加载音效池，支持快速连敲重叠播放并根据连敲间隔动态微调音量。
- **经文展示**：支持在主界面显示自定义经文（最多 50 字符），可随时开启或隐藏。
- **数据统计与图表**：实时记录本次、今日与历史总计次数；统计页提供近 7 天敲击柱状图、连续打卡天数与历史单日最高记录。
- **每日目标与达成庆祝**：支持自定义每日敲击目标，达成目标时触发带粒子动效的「功德圆满」弹窗。
- **系统托盘与桌面浮窗**：支持常驻系统托盘，点击托盘图标弹出独立桌面浮窗（支持一键自动重复敲击、快捷回首页与退出）。
- **个性化与窗口控制**：支持浅色 / 深色 / 跟随系统主题切换、窗口置顶、音量与静音设置，以及一键打开应用日志目录。
- **单实例与本地持久化**：基于 Windows App SDK 单实例重定向与本地 SQLite 数据库（EF Core）安全存储统计与设置数据。

---

## 🛠️ 技术栈与项目结构

### 技术栈

- **框架与运行时**：.NET 11、WinUI 3、Windows App SDK
- **架构模式**：MVVM（CommunityToolkit.Mvvm）、依赖注入（Microsoft.Extensions.Hosting）
- **界面与动效**：CommunityToolkit.WinUI、WinUIEx、DesktopFlyouts.WinUI、LiveCharts2、XAML Behaviors
- **数据与日志**：Entity Framework Core（SQLite）、Serilog

### 目录结构

```text
├── assets/                     # README 展示图与图标资源
├── src/
│   ├── WoodenFishApp.slnx      # 解决方案文件
│   ├── Directory.Build.props   # 全局构建属性
│   ├── Directory.Packages.props# 中央包版本管理 (CPM)
│   ├── WoodenFishApp/          # WinUI 3 桌面主程序
│   │   ├── Activation/         # 应用启动与激活处理
│   │   ├── Assets/             # 图标、字体、音效等资源
│   │   ├── Helpers/            # 托盘管理、运行时工具等
│   │   ├── Models/             # 应用状态模型
│   │   ├── Services/           # 导航、音效、持久化、统计等服务
│   │   ├── Settings/           # 主题、语言、托盘设置管理
│   │   ├── Styles/             # 样式与主题资源字典
│   │   ├── ViewModels/         # MVVM 视图模型
│   │   └── Views/              # 页面、浮窗与自定义控件
│   └── WoodenFishApp.Core/     # 数据访问与核心服务库
│       ├── DataAccess/         # EF Core DbContext、实体、配置与迁移
│       ├── Helpers/            # JSON 序列化辅助类
│       └── Services/           # 文件读写服务
├── LICENSE.txt                 # MIT 开源许可证
└── README.md
```

---

## 🚀 快速开始

### 环境要求

- **操作系统**：Windows 10（版本 1809 / Build 17763 及以上）或 Windows 11（x64）
- **开发工具**：Visual Studio（勾选 **Windows 应用程序开发** 工作负载）
- **SDK**：.NET 11 SDK 与 Windows 11 SDK（10.0.26100.0）

### 克隆与构建

1. 克隆仓库：

   ```bash
   git clone https://github.com/hippieZhou/WoodenFishApp.git
   cd WoodenFishApp
   ```

2. 使用 Visual Studio 打开 `src/WoodenFishApp.slnx`，选择 `x64` 平台并运行调试；或通过命令行构建：

   ```bash
   dotnet build src/WoodenFishApp/WoodenFishApp.csproj -p:Platform=x64
   ```

---

## 🤝 参与贡献

欢迎提交 [Issue](https://github.com/hippieZhou/WoodenFishApp/issues) 反馈 Bug 或提出新想法，也欢迎直接发起 Pull Request！

1. Fork 本仓库
2. 创建特性分支：`git checkout -b feat/your-feature`
3. 提交更改：`git commit -m "feat: add your feature"`
4. 推送分支：`git push origin feat/your-feature`
5. 提交 Pull Request

提交 PR 前请确保项目在 `x64` 平台下能够正常编译（0 错误）并验证基本交互。

---

## 🙏 致谢

本项目得益于以下优秀的开源项目与资源：

- [WinUI 3](https://github.com/microsoft/microsoft-ui-xaml) & [Windows App SDK](https://github.com/microsoft/WindowsAppSDK)
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) & [CommunityToolkit.WinUI](https://github.com/CommunityToolkit/Windows)
- [WinUIEx](https://github.com/dotMorten/WinUIEx)
- [DesktopFlyouts.WinUI](https://github.com/0x5bfa/DesktopFlyouts)
- [LiveCharts2](https://github.com/beto-rodriguez/LiveCharts2)
- [XamlBehaviors](https://github.com/CommunityToolkit/XamlBehaviors)
- [Entity Framework Core](https://github.com/dotnet/efcore)
- [Serilog](https://github.com/serilog/serilog)
- [LXGW WenKai (霞鹜文楷)](https://github.com/lxgw/LxgwWenKai)

---

## 📄 开源协议

本项目源代码基于 **[MIT License](LICENSE.txt)** 开源。

> **第三方资源声明**：项目中包含的字体、图片、音频及引用的第三方 NuGet 包各自遵循其原始许可证，在二次分发时请遵守相应资源的许可要求。
