<p align="center"><img src="docs/dayowl.png" width="96" alt="DayOwl"></p>

<h1 align="center">DayOwl（白天的猫头鹰）</h1>

<p align="center"><b>白天不睡，让您的电脑也不睡；晚上按时睡觉。</b></p>

<p align="center"><a href="README.md">Русский</a> · <a href="README.en.md">English</a> · <b>中文</b></p>

DayOwl 通过轻轻晃动鼠标指针，防止 Windows 进入空闲状态（屏幕保护程序、睡眠、“离开”状态）。与真正的猫头鹰不同，它白天工作，晚上会可靠地自动关闭。

## 下载

**[最新版本 →](https://github.com/ps1h/dayowl/releases/latest)**

| 文件 | 适用于 |
|---|---|
| `DayOwl-win-x64.zip` | **几乎所有人。** 无需安装其他组件 |
| `DayOwl-win-x64-net10.zip` | 同一程序，体积约小 8 倍。需要安装 [.NET 10 桌面运行时](https://dotnet.microsoft.com/download/dotnet/10.0) |
| `DayOwl-win-arm64.zip`、`DayOwl-win-arm64-net10.zip` | ARM 处理器的 Windows 设备（骁龙笔记本、Surface Pro X）。无法在普通电脑上运行 |

解压到任意文件夹并运行 `DayOwl.exe`。`DayOwl.dll.config` 必须与 exe 放在同一文件夹，否则无法读取设置。

## 功能

- **按状态着色的托盘图标**：晃动时为绿色，停止时为红色。
- **定时自动停止**：在设定时间（默认 23:00）停止晃动。即使那时电脑处于睡眠状态，唤醒后也会立即停止。重新开启需手动操作。
- **快捷键** `Ctrl+Shift+J`：在任何地方开启或关闭晃动。
- **可选托盘图标**：经典鼠标、咖啡、猫头鹰（默认）、幽灵、机器人、猫或火箭，均为像素风格，并按状态显示绿色或红色。
- **始终显示在托盘中**：图标始终显示在时钟旁边，而不是隐藏在 Windows 11 的 `^` 溢出区域中；窗口打开时也不会消失。
- **四种晃动模式**：普通、禅（系统“认为”指针在移动，但指针实际不动）、圆形、直线。
- **界面语言**：俄语、英语、中文，可在设置中切换，无需重启。

## 使用方法

- 勾选 **“启用晃动”** 开始，取消勾选即停止。标题栏的最小化按钮将窗口收进托盘，关闭按钮退出程序。
- **“⚙ 设置”** 中包含其他选项：模式、间隔、距离、随机间隔、锁定时暂停、启动时最小化、自动停止时间、语言、托盘图标和始终显示在托盘中。
- 设置会在每次运行之间保存。除非使用 `-j` 参数，启动后晃动始终处于关闭状态。

命令行选项：

```
DayOwl [选项]
  -j, --jiggle                启动时即开始晃动。
  -m, --minimized             启动时最小化。
  -o, --mode <模式>           Normal、Zen、Circle 或 Linear。
  -r, --random                启用随机间隔。
  -s, --seconds <秒>          晃动间隔（秒）。[默认：60]
  -d, --distance <倍率>       晃动距离倍率。[默认：1]
  -g, --settings              显示设置面板。
  -l, --respect-locked-state  工作站锁定时暂停。
  --stop-jiggling             通知正在运行的 DayOwl 停止晃动，然后退出。
  -?, -h, --help              帮助。
  --version                   版本。
```

## 从源代码构建

需要 Windows 上的 .NET 10 SDK。

```
dotnet publish DayOwl/DayOwl.csproj -c Release -p:PublishProfile=standalone-x64
```

生成的文件位于 `DayOwl/bin/Release/publish/standalone-x64/DayOwl.exe`。

## 许可证与作者

Microsoft Public License（修改版）——请参阅 [LICENSE](LICENSE)，包括其中的使用限制。

DayOwl 基于 Alistair J. R. Young 和 Dimitris Panokostas 的原始代码；根据许可证要求，保留其版权声明。
