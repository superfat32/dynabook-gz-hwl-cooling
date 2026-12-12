# Dynabook GZ/HWL 散热档位切换工具

在 Windows 上查看 dynabook GZ/HWL 当前的原厂散热档位，一键切换到 0 档或 1 档。每次切换后，工具都会重新向驱动查询实际档位，并在窗口中显示读回结果。

## 使用

1. 下载 `DynabookCooling.exe` 并双击打开。窗口首次打开时会显示当前档位。
2. 点击「切到 0 档」或「切到 1 档」。收到目标档位的读回值后，窗口显示「已确认切换」和查询时间。
3. 点击「刷新」可再次查询。驱动调用失败时，窗口会显示错误信息。

在 dynabook GZ/HWL W6GZHW7CBL、i7-1360P、BIOS 8.60、EC 3.70 上测试过。该机器在接电、CPU 持续满载时，0 档约 20 W，1 档约 17 W。窗口显示的是固件报告的档位，实际功耗随负载和机器状态变化。

## 系统要求与实现

使用 64 位 Windows、.NET Framework 4.5 或更高版本，以及机器自带的 Dynabook DVALZ 驱动。程序通过 WMI 检查机型，然后通过原厂 HCI 接口 `0x007F` 查询或设置散热档位。设置后立即独立查询，读回档位与目标不一致时最多再查询三次。程序退出后结束运行。

## 从源码编译

在 64 位 Windows 上安装 .NET Framework 4.x 编译器和程序集后，在项目目录双击 `build.cmd`，或在终端执行：

```bat
build.cmd
```

生成的 `DynabookCooling.exe` 位于同一目录。完整 C# 源码在 `CoolingMode.cs`。
