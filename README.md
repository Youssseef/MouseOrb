# MouseOrb — Spatial Gesture Studio & Radial HUD for Windows

> A fast, free, open-source spatial radial gesture launcher for Windows — crafted with VisionOS liquid-glass aesthetics, PerMonitorV2 multi-screen precision, zero telemetry, and full bilingual parity (EN / AR RTL).

---

## Highlights

- **Spatial Dual-Orbit HUD**: Summon up to 16 customizable actions (8 inner core + 8 outer ring) directly under your cursor via long-press, hover-dwell, or global hotkey.
- **PerMonitorV2 Multi-Screen Precision**: Crisp native vector rendering across mixed-DPI multi-monitor layouts (e.g., 4K 200% + 1080p 125%) with negative coordinate support and monitor work-area clamping.
- **Zero-Telemetry & Local-First Privacy**: Runs 100% locally. No accounts, no tracking, no hardware IDs, no killswitches, and 0.0% idle CPU footprint via Win32 `WH_MOUSE_LL` hooks.
- **1-Click Native Update Center**: Built-in GitHub Releases updater with live download progress, strict HTTPS GitHub host allowlisting, and automatic `SHA-256` checksum verification (`SHA256SUMS.txt`).
- **Native Bilingual & RTL Parity**: 100% English and Arabic translation coverage with live `RightToLeft` layout mirroring.
- **App-Aware Workspaces & Macro Studio**: Auto-switch workspaces per foreground app (`VS Code`, `Figma`, `Chrome`, etc.), build multi-step keystroke/delay/text macros, and export/import `.json` backups.

---

## Download

Download the latest Windows 10/11 (64-bit) portable bundle from **[GitHub Releases](https://github.com/Youssseef/MouseOrb/releases/latest)**:

- **`MouseOrb-win-x64.zip`** *(Recommended — self-contained, zero prerequisites)*
- **`MouseOrb-win-x64-framework-dependent.zip`** *(Lightweight — requires .NET 8 Desktop Runtime)*
- **`SHA256SUMS.txt`** *(Cryptographic checksums for integrity verification)*

---

## Tech Stack & Architecture

- **Runtime**: .NET 8 (C# / WPF, XAML)
- **Architecture**: Single-responsibility modular services & controllers (Rule 16: every source file strictly `< 250 lines`)
- **Native APIs**: Win32 `user32.dll` (`WH_MOUSE_LL`, `SetWindowPos`, `MonitorFromPoint`), `shcore.dll` (`GetDpiForMonitor`)
- **Automated Releases**: GitHub Actions CI/CD (`.github/workflows/release.yml`)

```
MouseOrb/
├── MouseOrb/                    # Core WPF Application (.NET 8)
│   ├── Core/                    # Mouse hook, long-press detector, action executor
│   ├── Models/                  # Settings, profiles, presets, templates
│   ├── Services/                # Localization, updates, audio, tray, backups
│   ├── Settings/                # VisionOS Studio, controllers, controls, dialogs
│   ├── Themes/                  # VisionOS glass resources & vector icons
│   └── UI/                      # Radial HUD, PerMonitorV2 geometry, animations
├── MouseOrb.Core.Tests/         # xUnit automated test suite
├── .github/workflows/           # Automated test, build & GitHub Release pipeline
├── index.html                   # Static public landing & download page
└── MouseOrb.sln                 # Visual Studio / .NET solution
```

---

## Build from Source

### Prerequisites
- Windows 10/11 (64-bit)
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Commands
```powershell
git clone https://github.com/Youssseef/MouseOrb.git
cd MouseOrb

# Run automated unit tests
dotnet test MouseOrb.sln --configuration Release

# Build & run
dotnet run --project MouseOrb/MouseOrb.csproj
```

---

## Publishing a New Release

Tagging a version triggers `.github/workflows/release.yml` automatically:
```powershell
git tag v1.1.0
git push origin v1.1.0
```
GitHub Actions runs all tests, publishes both ZIP archives, computes `SHA256SUMS.txt`, and creates the GitHub Release — immediately making it available in MouseOrb's in-app Update Center.

---

## About & License

Crafted by **Youssef** — creator of **SparkGen**.  
Licensed under the **[MIT License](LICENSE)**.
