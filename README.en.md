# dynabook GZ/HWL Cooling Mode Switcher

**[日本語](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md)**

**[Download the Windows x64 executable](https://github.com/superfat32/dynabook-gz-hwl-cooling/raw/refs/heads/main/DynabookCooling.exe)**

Open `DynabookCooling.exe` to see the current cooling mode. Choose **Switch to mode 0** or **Switch to mode 1**. The app reads the mode back from the Dynabook driver and confirms the switch when the reported value matches your selection. Choose **Refresh** to check again.

The language menu in the upper right offers Japanese, Simplified Chinese and English. Each launch uses the Windows display language, with English as the fallback.

**Mode 0 gives the CPU more power headroom under sustained load.** On this unit, sustained CPU package power rose from about 17 W in mode 1 to about 20 W in mode 0. Under light workloads, the CPU still adjusts its clock speed and power draw to demand. For example, in mode 0 we recorded about 10.8 W at 9% CPU utilization. The tool requests an OEM cooling profile. The underlying firmware limit has yet to be identified.

## Why this project exists

This started with an i7-1360P laptop taking longer than expected to finish the same task as a cloud PC. On AC power with Windows set to Best performance, the laptop's CPU package power settled near 17 W under sustained load. ThrottleStop still reported a 28 W long-term power limit (PL1). To understand the gap, we logged temperatures and power limits and traced the cooling controls in the BIOS ACPI code.

A Japanese review provides an independent baseline. In July 2023, the比較 tested a manufacturer-supplied GZ/HW with the same i7-1360P and 16 GB of RAM. Its CPU ran at about 17 W under sustained load, matching what we saw before switching modes. The review identifies the product family and CPU but gives neither the HCI mode nor a matching retail SKU. [Read the original Japanese review](https://thehikaku.net/pc/toshiba/23dynabook-gz-hw.html)

The firmware exposed a Dynabook cooling-mode command through the OEM driver (HCI `0x007F`). During a single continuous CPU workload, switching **mode 1 → 0 → 1** moved package power from **about 17 → 20 → 17 W** while the reported PL1 stayed at 28 W. In a separate ten-minute run, mode 0 sustained about 20 W at an average CPU temperature of about 71 °C.

This app puts the mode switch and its readback into a small window so owners can see which profile is active and verify a change during everyday use. The firmware logic that assigns a wattage to each mode remains unknown. We also have no matched workload timings that quantify how much of the original cloud-PC performance gap those extra 3 W explain.

## Requirements and measurements

Requires 64-bit Windows, .NET Framework 4.5 or later, and the original Dynabook DVALZ driver. Tested on a dynabook GZ/HWL W6GZHW7CBL with an i7-1360P, BIOS 8.60 and EC 3.70. Under sustained CPU load on AC power, this unit drew about 20 W of CPU package power in mode 0 and 17 W in mode 1. The window reports the selected mode. Power varies with workload and operating conditions.

## Performance, frequency and temperature

With AC power connected, we kept a 16-thread SHA-256 workload running and switched 1 → 0 → 1. Each phase lasted 48 seconds. We compared the final 30 seconds of each phase.

| Measurement | Mode 1 | Mode 0 | Back to mode 1 |
|---|---:|---:|---:|
| SHA-256 throughput (MiB/s) | 480.7 | 538.3 | 479.6 |
| Windows-reported CPU frequency (median) | 1.90 GHz | 1.90 GHz | 1.90 GHz |
| EC-reported CPU temperature (median) | 66 °C | 71 °C | 65 °C |

Mode 0 processed about 12% more data per second than the average of the two mode 1 phases in this workload. We sampled the Windows `Processor Information(_Total)\Processor Frequency` counter once per second. This aggregate reading cannot resolve effective clocks for P-cores and E-cores individually. In a separate package-power test using the same mode sequence, the three settled intervals had medians of 16.80, 19.99 and 16.97 W.

## Why Windows Best performance still left the machine in mode 1

Windows was already set to Best performance when the OEM interface reported mode 1. The OEM eco Utility setting `SyncCoolingWithPowerSlider` was 0 on the test machine, consistent with the two settings operating independently. We have no statement from Dynabook explaining why it uses this configuration. From the perspective of someone selecting the highest performance setting in Windows, we consider this a **possible integration bug**. The manufacturer has not confirmed that diagnosis.

## Beyond 20 W and support for other models

About 20 W is the highest sustained level verified on this unit. With the OEM `ThermalControlAlternativeMode` option enabled in mode 0, a three-minute test still averaged 19.99 W. Establishing sustained 25 W or 28 W operation would require identifying a higher platform limit that can be selected, then validating temperatures and stability. The current tool selects modes 0 and 1.

Other models may implement different commands or assign different meanings to these values. Their behavior is unverified. The executable checks the manufacturer and the Windows model name and calls the driver only on a matching `dynabook GZ/HWL`.

## Build

Place the [C# source](CoolingMode.cs) and [build script](build.cmd) in the same directory. Run `build.cmd` on Windows with the 64-bit .NET Framework 4.x C# compiler installed. The executable is written to the same directory.
