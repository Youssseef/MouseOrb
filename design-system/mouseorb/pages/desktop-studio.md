# MouseOrb Studio & Radial HUD Design System Override

> **Scope:** Overrides `MASTER.md` specifically for native Windows 11 Desktop UI (WPF / DirectComposition).
> **Aesthetic Archetype:** Liquid Glass + Raycast / Linear Dark Utility.
> **Standard:** 100% Zero-Emoji Policy — Pure SVG Lucide vector geometry only.

---

## 1. Native Windows Color Tokens (Dark Glassmorphism)

| Token Name | Hex / Alpha | WPF StaticResource | Semantic Purpose |
| :--- | :--- | :--- | :--- |
| **Void Base** | `#080D1A` | `VoidBg` | Primary root canvas background |
| **Glass Backdrop** | `#D9080D1A` (85% alpha) | `GlassBg` | Translucent frosted glass window surface |
| **Surface Card** | `#E60E1626` (90% alpha) | `SurfaceCard` | Inspector panels, profile cards |
| **Surface Hover** | `rgba(255,255,255,0.06)` | `SurfaceHover` | Button / sector hover state |
| **Nebula Violet** | `#7C3AED` | `Nebula` | Primary brand accent, core system actions |
| **Aurora Cyan** | `#22D3EE` | `Aurora` | Folders, sub-rings, focused sector rim |
| **Emerald Active** | `#10B981` | `Emerald` | Hook Active status, verified indicators |
| **Amber Warning** | `#F59E0B` | `Amber` | High sector density warning, caution |
| **Rose Destructive**| `#F43F5E` | `Danger` | Delete, destructive reset, hook disabled |
| **Border Subtle** | `rgba(255,255,255,0.08)` | `BorderSubtle` | Standard container division lines |
| **Border Active** | `rgba(255,255,255,0.20)` | `BorderActive` | Selected cards, active inputs |
| **Text Primary** | `#F8FAFC` | `TextPrimary` | Headings, labels, primary readable text |
| **Text Muted** | `#94A3B8` | `TextMuted` | Descriptions, secondary telemetry |
| **Text Dim** | `#64748B` | `TextDim` | Category headers, hotkey keybindings |

---

## 2. Interaction & UX Law Standards

### A. Fitts's Law (Radial Geometry)
- **Central Deadzone:** `25px` radius (50px diameter) circle around cursor. Movement inside this zone does not activate sectors, preventing accidental clicks.
- **Inner Wheel Boundary:** `55px` radius from center.
- **Outer Wheel Boundary:** `155px` radius from center (100px sector depth).
- **Sub-Ring Boundary:** `160px` to `210px` for hierarchical folders.

### B. Hick's Law (Sector Density Control)
- **Optimal Slices:** 4 to 8 slices per ring (angles between `45°` and `90°`).
- **Overcrowding Threshold:** > 8 slices triggers a subtle amber density warning badge (`HIGH DENSITY: Angle < 45°`). Suggest nesting into sub-rings.

### C. Zero-Emoji Compliance Standard
- **Forbidden:** No raw Unicode emojis (`⚡`, `🖱️`, `⏱️`, `📸`, `🖥️`, `🔇`, `🗕`, `📑`, `📋`, `🧮`, `📁`, `⚙️`, `🔒`, `🌙`, `＋`, `📤`, `📥`, `🔄`).
- **Mandatory:** Pure vector SVG geometry rendered via `VectorIcons.CreateVectorPath()` with crisp 1.5–2.0 stroke styling.

---

## 3. Micro-Interaction & Animation Timing

- **Radial Menu Spawn:** `120ms` Spring Scale (`0.85 -> 1.0`, `ease: back.out`).
- **Radial Menu Dismiss:** `80ms` Linear Fade (`1.0 -> 0.0`).
- **Sector Hover Feedback:** `60ms` fill brightness shift (`+12%` lightness, `Scale 1.03`).
- **Center HUD Morpher:** `100ms` cross-fade between active sector icons and labels.
