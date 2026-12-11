# Security Policy

## Privacy & Zero-Telemetry Guarantee
MouseOrb is a 100% local-first Windows utility:
- **Zero telemetry or analytics:** No usernames, hostnames, hardware IDs, keystrokes, or usage data are ever collected or transmitted.
- **Transparent update checks:** The optional in-app Update Center queries only the public GitHub Releases API (`https://api.github.com/repos/Youssseef/MouseOrb/releases/latest`) with zero query parameters, enforces an HTTPS GitHub host allowlist, and verifies every downloaded archive against `SHA256SUMS.txt` before applying an update.

## Reporting a Vulnerability
If you discover a security vulnerability in MouseOrb, please **do not** open a public issue. Instead, report it privately via GitHub Security Advisories on `https://github.com/Youssseef/MouseOrb/security/advisories/new`. We will acknowledge your report within 48 hours.
