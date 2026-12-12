# Dynabook GZ/HWL Performance Boost

[日本語](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md)

**[Download the Windows x64 executable](https://github.com/superfat32/dynabook-gz-hwl-cooling/releases/latest/download/DynabookCooling.exe)**

Switch the laptop’s built-in cooling profile with one click to give the CPU more headroom under sustained load. On our test unit, mode 0 raised sustained CPU package power from about **17 W to 20 W** and increased SHA-256 throughput by about **12%**. During light use, clock speed and power still adjust to demand.

## Use it

Open the EXE and choose **Switch to mode 0**. The app queries the Dynabook driver again to confirm the active mode. Choose **Switch to mode 1** to switch back. Requires 64-bit Windows, .NET Framework 4.5 or later, and the original Dynabook DVALZ driver.

## Measured results

We kept the same Core i7-1360P laptop plugged in and under load while switching **1 → 0 → 1**. Both package power and throughput returned close to their starting values.

| Measurement | Mode 1 | Mode 0 | Back to mode 1 |
|---|---:|---:|---:|
| Sustained CPU package power | 16.8 W | **20.0 W** | 17.0 W |
| SHA-256 throughput | 481 MiB/s | **538 MiB/s** | 480 MiB/s |
| CPU temperature | 66 °C | 71 °C | 65 °C |
| Windows-reported aggregate CPU frequency | 1.90 GHz | 1.90 GHz | 1.90 GHz |

Power was measured in a separate run with the same mode sequence. The other three rows come from a 16-thread SHA-256 test comparing the final 30 seconds of each 48-second phase. The Windows frequency counter cannot resolve effective P-core and E-core clocks individually. In a separate ten-minute run, mode 0 sustained about 20 W at an average CPU temperature of 71 °C.

## Why we built it

The laptop took longer than a cloud PC to finish the same job. Even with Windows set to Best performance, CPU package power settled near 17 W. A Japanese review of the GZ/HW with the same i7-1360P also reported about 17 W. We traced the OEM cooling-profile command (`HCI 0x007F`) and tested it by switching modes in both directions. [Original Japanese review](https://thehikaku.net/pc/toshiba/23dynabook-gz-hw.html)

On our unit, the OEM setting `SyncCoolingWithPowerSlider` was 0, and choosing Best performance in Windows left the cooling profile in mode 1. We consider this a possible integration bug. Dynabook’s design intent is unconfirmed.

**Compatibility.** Tested on the GZ/HWL W6GZHW7CBL with BIOS 8.60 and EC 3.70. The app checks the model at startup. Other models and sustained operation at 25 W or 28 W remain unverified.

**Build.** Place the [C# source](CoolingMode.cs) and [build script](build.cmd) in the same directory and run `build.cmd` on Windows with the 64-bit .NET Framework 4.x C# compiler installed.
