# Contributing to MouseOrb

Thank you for your interest in contributing to **MouseOrb**!

## Development Prerequisites
- Windows 10 or Windows 11 (64-bit)
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Local Setup
```powershell
git clone https://github.com/Youssseef/MouseOrb.git
cd MouseOrb
dotnet test MouseOrb.sln -c Release
dotnet run --project MouseOrb/MouseOrb.csproj
```

## Engineering Standards
- **Modularity (Rule 16):** Keep every `.cs` and `.xaml` file strictly under **250 lines**. Decompose new features into single-responsibility services, controllers, or controls.
- **Zero Telemetry:** Never introduce analytics, hardware identifiers, usernames, or silent background tracking.
- **Pure Vector UI:** Use Lucide-style SVG vector paths (`VectorIcons.cs`) and clean typography — no UI emojis.
- **Full Bilingual Parity (EN / AR):** Every user-facing string must exist in both `EnglishCatalog.cs` and `ArabicCatalog.cs`, with native RTL layout verification.
- **Tests:** Add or update xUnit tests in `MouseOrb.Core.Tests` for any new logic and confirm `dotnet test` passes with 0 failures before opening a Pull Request.
