# dynabook GZ/HWL 散热档位切换工具

**[日本語](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md)**

**[下载 Windows 64 位 EXE](https://github.com/superfat32/dynabook-gz-hwl-cooling/raw/refs/heads/main/DynabookCooling.exe)**

双击 `DynabookCooling.exe` 可查看当前档位。点击「切到 0 档」或「切到 1 档」后，程序会重新向原厂驱动查询，读回值与目标一致才显示切换成功。「刷新」可再次确认当前档位。

右上角可以选择日本語、简体中文或 English。每次启动时跟随 Windows 显示语言，其他语言默认使用英文。

## 为什么做这个工具

最初的问题是，这台 i7-1360P 笔记本跑同一项工作时，比预期性能相近的云电脑慢。接上电源、把 Windows 调到「最佳性能」后，CPU 持续满载一段时间仍会回落到约 17 W。奇怪的是，ThrottleStop 读到的长期功耗限制（PL1）一直是 28 W。为了找出这两个数字为什么不同，我们记录了功耗、温度和限频状态，又检查了 BIOS 的 ACPI 代码。

代码里有一个 Dynabook 原厂散热模式接口（HCI `0x007F`）。在同一次持续负载中，把模式从 **1 档切到 0 档，再切回 1 档**，CPU 封装功耗跟着从 **约 17 W 升到 20 W，又回到 17 W**，期间 PL1 始终显示 28 W。另一次 10 分钟满载测试中，0 档稳定在约 20 W，CPU 平均温度约 71 ℃。

这个工具把实验中的切档和读回操作做成了按钮，平时也能查看本机选了哪个散热档位，切换后立即确认。固件内部如何决定每档的具体瓦数，目前仍未定位；最初与云电脑的耗时差距，有多少能由这 3 W 解释，也还没有同任务对照数据。

## 适用范围和实测

需要 64 位 Windows、.NET Framework 4.5 或更新版本，以及 Dynabook 原厂 DVALZ 驱动。已在 dynabook GZ/HWL W6GZHW7CBL（i7-1360P、BIOS 8.60、EC 3.70）实测。接电、CPU 持续满载时，0 档约 20 W，1 档约 17 W。窗口显示固件读回的档位，实际功耗随负载和使用环境变化。

## 编译

把 [C# 源码](CoolingMode.cs) 和 [build.cmd](build.cmd) 放在同一目录，在装有 64 位 .NET Framework 4.x C# 编译器的 Windows 上运行 `build.cmd`，即可在同一目录生成 EXE。
