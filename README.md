# MouseOrb — Spatial Gesture Studio & Radial HUD for Windows

![MouseOrb — 16-Action Radial HUD Overview](web/readme-banner.jpg)

> A fast, free, open-source spatial radial gesture launcher for Windows — crafted with VisionOS liquid-glass aesthetics, PerMonitorV2 multi-screen precision, zero telemetry, and full bilingual parity (EN / AR RTL).

**[Download & Interactive Preview (mouseorb.vercel.app)](https://mouseorb.vercel.app)** • **[GitHub Releases](https://github.com/Youssseef/MouseOrb/releases/latest)** • **[Built by Youssef Wael](https://www.youssefwael.com)** • **[SparkGen](https://www.sparkgen.net/)**

---

## Download

Get the latest Windows 10/11 (64-bit) portable release from **[mouseorb.vercel.app](https://mouseorb.vercel.app)** or **[GitHub Releases](https://github.com/Youssseef/MouseOrb/releases/latest)**:

- **`MouseOrb-win-x64.zip`** *(Recommended — self-contained, zero prerequisites)*
- **`MouseOrb-win-x64-framework-dependent.zip`** *(Lightweight — requires .NET 8 Desktop Runtime)*
- **`SHA256SUMS.txt`** *(Cryptographic checksums for integrity verification)*

---

## Highlights

- **Spatial Dual-Orbit HUD**: Summon up to 16 customizable actions (8 inner core + 8 outer ring) directly under your cursor via long-press, hover-dwell, or global hotkey (`Alt+Q`).
- **PerMonitorV2 Multi-Screen Precision**: Crisp native vector rendering across mixed-DPI multi-monitor layouts (e.g., 4K 200% + 1080p 125%) with negative coordinate support and monitor work-area clamping.
- **Zero-Telemetry & Local-First Privacy**: Runs 100% locally. No accounts, no tracking, no hardware IDs, no killswitches, and 0.0% idle CPU footprint via Win32 `WH_MOUSE_LL` hooks.
- **1-Click Native Update Center**: Built-in GitHub Releases updater with live download progress, strict HTTPS GitHub host allowlisting, and automatic `SHA-256` checksum verification (`SHA256SUMS.txt`).
- **Native Bilingual & RTL Parity**: 100% English and Arabic translation coverage with live `RightToLeft` layout mirroring.
- **App-Aware Workspaces & Macro Studio**: Auto-switch workspaces per foreground app (`VS Code`, `Figma`, `Chrome`, etc.), build multi-step keystroke/delay/text macros, and export/import `.json` backups.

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
├── web/                         # Landing page CSS, bilingual i18n, radial simulator
├── .github/workflows/           # Automated test, build & GitHub Release pipeline
├── index.html                   # Public landing & download page (mouseorb.vercel.app)
└── MouseOrb.sln                 # Visual Studio / .NET solution
```

---

## Build from Source

```powershell
git clone https://github.com/Youssseef/MouseOrb.git
cd MouseOrb
dotnet test MouseOrb.sln --configuration Release
dotnet run --project MouseOrb/MouseOrb.csproj
```

---

## About the Maker & SparkGen Ecosystem

Crafted by **Youssef Wael** — Product Designer & Design Engineer.

- **Portfolio:** [youssefwael.com](https://www.youssefwael.com)
- **LinkedIn:** [linkedin.com/in/youssef-waell](https://www.linkedin.com/in/youssef-waell)
- **Behance:** [behance.net/youssef-wael](https://www.behance.net/youssef-wael)
- **Figma Community:** [figma.com/@youssefwael](https://www.figma.com/@youssefwael)
- **SparkGen:** [sparkgen.net](https://www.sparkgen.net/) • [SparkFamily](https://www.sparkgen.net/family) • [SparkGen Figma Plugin](https://www.figma.com/community/plugin/1595489854176377254/sparkgen)

Licensed under the **[MIT License](LICENSE)**.
