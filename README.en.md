# dynabook GZ/HWL Cooling Mode Switcher

**[日本語](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md)**

**[Download the Windows x64 executable](https://github.com/superfat32/dynabook-gz-hwl-cooling/raw/refs/heads/main/DynabookCooling.exe)**

Open `DynabookCooling.exe` to see the current cooling mode. Choose **Switch to mode 0** or **Switch to mode 1**. The app reads the mode back from the Dynabook driver and confirms the switch when the reported value matches your selection. Choose **Refresh** to check again.

The language menu in the upper right offers Japanese, Simplified Chinese and English. Each launch uses the Windows display language, with English as the fallback.

## Why this project exists

This started with an i7-1360P laptop taking longer than expected to finish the same task as a cloud PC. On AC power with Windows set to Best performance, the laptop's CPU package power settled near 17 W under sustained load. ThrottleStop still reported a 28 W long-term power limit (PL1). To understand the gap, we logged temperatures and power limits and traced the cooling controls in the BIOS ACPI code.

The firmware exposed a Dynabook cooling-mode command through the OEM driver (HCI `0x007F`). During a single continuous CPU workload, switching **mode 1 → 0 → 1** moved package power from **about 17 → 20 → 17 W** while the reported PL1 stayed at 28 W. In a separate ten-minute run, mode 0 sustained about 20 W at an average CPU temperature of about 71 °C.

This app puts the mode switch and its readback into a small window so owners can see which profile is active and verify a change during everyday use. The firmware logic that assigns a wattage to each mode remains unknown. We also have no matched workload timings that quantify how much of the original cloud-PC performance gap those extra 3 W explain.

## Requirements and measurements

Requires 64-bit Windows, .NET Framework 4.5 or later, and the original Dynabook DVALZ driver. Tested on a dynabook GZ/HWL W6GZHW7CBL with an i7-1360P, BIOS 8.60 and EC 3.70. Under sustained CPU load on AC power, this unit drew about 20 W of CPU package power in mode 0 and 17 W in mode 1. The window reports the selected mode. Power varies with workload and operating conditions.

## Build

Place the [C# source](CoolingMode.cs) and [build script](build.cmd) in the same directory. Run `build.cmd` on Windows with the 64-bit .NET Framework 4.x C# compiler installed. The executable is written to the same directory.
