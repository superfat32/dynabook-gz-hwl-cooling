# Dynabook GZ/HWL 性能突破工具

[日本語](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md)

**[下载 Windows 64 位 EXE](https://github.com/superfat32/dynabook-gz-hwl-cooling/releases/latest/download/DynabookCooling.exe)**

一键切换 Dynabook 原厂散热模式，让 CPU 在持续重载时用上更多功耗余量。在测试机上，切到 0 档后，持续满载功耗从约 **17 W 升至 20 W**，SHA-256 吞吐量提高约 **12%**。轻负载时 CPU 仍按需调频、调整功耗。

## 怎么用

双击 EXE，点击 **「切到 0 档」**。工具会从原厂驱动读回档位，显示「已确认切换到 0 档」。想切回时点「切到 1 档」。需要 64 位 Windows、.NET Framework 4.5 或更新版本及 Dynabook 原厂 DVALZ 驱动。

## 实际提升有多少？

接电，在同一台 i7-1360P 上保持负载，按 **1 → 0 → 1** 切换。切回后，功耗和吞吐量也回到了起点附近。

| 实测指标 | 1 档 | 0 档 | 切回 1 档 |
|---|---:|---:|---:|
| 持续 CPU 封装功耗 | 16.8 W | **20.0 W** | 17.0 W |
| SHA-256 吞吐量 | 481 MiB/s | **538 MiB/s** | 480 MiB/s |
| CPU 温度 | 66 ℃ | 71 ℃ | 65 ℃ |
| Windows 报告的汇总频率 | 1.90 GHz | 1.90 GHz | 1.90 GHz |

功耗来自独立的切档测试。其余三项来自 16 线程 SHA-256 测试，每档 48 秒，比较最后 30 秒。频率为 Windows 汇总读数，无法区分 P 核和 E 核的有效频率。另一次 10 分钟满载测试中，0 档持续约 20 W，CPU 平均约 71 ℃。

## 为什么做这个工具？

这台笔记本跑同一项工作比云电脑慢。排查时发现，Windows 已选「最佳性能」，CPU 满载仍稳定在约 17 W；日本「the比較」测评的 GZ/HW 同样搭载 i7-1360P，也测到约 17 W。随后我们找到原厂散热模式接口 `HCI 0x007F`，通过上面的来回切档实验验证了它的作用。[日本评测原文](https://thehikaku.net/pc/toshiba/23dynabook-gz-hw.html)

本机的原厂联动设置 `SyncCoolingWithPowerSlider` 为 0，Windows 选「最佳性能」后原厂仍为 1 档。我们认为这可能是电源模式联动上的 bug，厂商的设计意图尚未确认。

**适用范围**　已验证 GZ/HWL W6GZHW7CBL（BIOS 8.60、EC 3.70）。程序会检查机型。其他机型的效果、持续 25 W 或 28 W 的可行性仍待验证。

**自行编译**　将 [C# 源码](CoolingMode.cs) 和 [build.cmd](build.cmd) 放在同一目录，在装有 64 位 .NET Framework 4.x C# 编译器的 Windows 上运行 `build.cmd`。
