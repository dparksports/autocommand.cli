# 🛡️ AutoCommand CLI

AutoCommand.Cli is the command-line companion of the AutoCommand Windows hardening family: a Spectre.Console menu application that audits a Windows machine's exposed network surfaces (SSTP/VPN miniports, Wi-Fi Direct hosted networks, kernel debug settings) and offers to switch them off. It is written for systems administrators and security-conscious Windows users, requires administrative privileges, and targets Windows 10/11 on .NET 10.

**Status: this is a source-only preview.** It does not build from this checkout - the project file references classes (WAN miniport removal, service control, the Gemini assistant) that live in a separate, private AutoCommand project and are not included here. See [Building](#️-building).

---

## 📊 System Hardening Overview

The following infographic illustrates how AutoCommand audits the local system, targets common exposures (VPN backdoors, ghost hotspots, kernel debug networks), and secures your perimeter:

```mermaid
graph TD
    %% Base Nodes
    A[🛡️ AutoCommand Console] -->|Starts with Admin Privs| B[🖥️ Live Security Dashboard]

    %% Audit & Remediation Paths
    subgraph Audit & Hardening Engine
        B -->|Check Statuses| C{🔍 Audit Scanner}
        C -->|SSTP Service Active| D[🔒 VPN Backdoors / WAN Miniports]
        C -->|Virtual Adapters Active| E[📶 Wi-Fi Direct Ghost Hotspots]
        C -->|KDNET / KDNIC Enabled| F[🔌 Kernel Debug Mode]
    end

    %% Mitigation Actions
    subgraph Active Perimeter Remediation
        D -->|Disable Service / Revoke| G[✔ WAN Miniports Secured]
        E -->|Uninstall Adapter / Disable| H[✔ Wi-Fi Direct Ghosting Stopped]
        F -->|Toggle Off Debugging| I[✔ KDNET Interface Hardened]
    end

    %% Success Terminal Node
    G & H & I --> L[🟢 System Perimeter: SECURED]

    %% Styles and Colors
    style A fill:#1e1e2e,stroke:#313244,stroke-width:2px,color:#cdd6f4
    style B fill:#313244,stroke:#45475a,stroke-width:2px,color:#cdd6f4
    style L fill:#a6e3a1,stroke:#a6e3a1,stroke-width:3px,color:#11111b
    style C fill:#f9e2af,stroke:#f9e2af,stroke-width:2px,color:#11111b
```

---

## ✨ What it does

Everything below is implemented in `Program.cs`; it runs as an interactive menu, not with command-line flags.

- **Live status dashboard**: on every loop iteration it reports the SSTP VPN service state (`ServiceController` on `SstpSvc`), the Wi-Fi Direct hosted-network state (`netsh wlan show hostednetwork`), the kernel debug state (`bcdedit /enum {current}`), and counts of WAN Miniport, Wi-Fi Direct and kernel-debug (KDNIC) adapters via WMI.
- **Toggle SSTP VPN Service & Miniports**: stops/disables `SstpSvc` and disables the SSTP/VPN miniport adapters (or re-enables them), with a confirmation prompt. The service and miniport helpers live in the external AutoCommand project.
- **Toggle WiFi Direct Ghost Hotspots**: stops and disallows (or allows) the wireless hosted network via `netsh`.
- **Uninstall WiFi Direct Adapter**: removes Wi-Fi Direct virtual adapters after confirmation (via the external `WanMiniportRemover`).
- **Toggle Kernel Debug Mode (KDNET)**: reads the current BCD entry and flips `bcdedit /debug` off or on (enabling asks for confirmation; a reboot is required).
- **Run Complete WAN Miniport Cleanup**: removes all WAN Miniport devices via SetupAPI after a DANGER confirmation.
- **Gemini AI Command Assistant** *(menu item present; backend not in this repo)*: a chat loop that sends your prompt to a `GeminiAssistantService` (default model `gemini-2.5-flash`, configurable via a `gemini_model_prefs.txt` file next to the executable), shows the suggested PowerShell command in a panel, and only executes it after you confirm. The service class itself is part of the private AutoCommand project, so this feature cannot work from this checkout alone.
- **Spectre.Console interface**: Figlet banner, status panels, rules, spinners and confirmation prompts throughout.

---

## 🛠️ Dashboard & Menu

When launched, AutoCommand draws a status grid. The app manifest requests `requireAdministrator` and the program exits with an error panel if it is not elevated:

```text
 ┌───────────────────────────────────────┐ ┌───────────────────────────────────────┐
 │ SSTP VPN BACKDOORS                    │ │ GHOST HOTSPOTS (WIFI DIRECT)          │
 │ Service: RUNNING                      │ │ Hosted Net: ACTIVE                    │
 │ Adapters Count: 8                     │ │ Adapters Count: 1                     │
 └───────────────────────────────────────┘ └───────────────────────────────────────┘
 ┌───────────────────────────────────────┐ ┌───────────────────────────────────────┐
 │ KERNEL DEBUG (KDNET)                  │ │ SYSTEM PERIMETER SUMMARY              │
 │ KDNET Status: ENABLED                 │ │ WAN Miniports: VULNERABLE             │
 │ Debug Adapters: 1                     │ │ WiFi Hotspots: VULNERABLE             │
 └───────────────────────────────────────┘ └───────────────────────────────────────┘
```

Menu choices:

- **`Toggle SSTP VPN Service & Miniports`**
- **`Toggle WiFi Direct Ghost Hotspots`**
- **`Uninstall WiFi Direct Adapter`**
- **`Toggle Kernel Debug Mode (KDNET)`**
- **`Run Complete WAN Miniport Cleanup`**
- **`Gemini AI Command Assistant`**
- **`Refresh Statuses`** / **`Exit`**

---

## 🔒 Privacy & Network

- The dashboard queries only the local system: `ServiceController`, `bcdedit`, `netsh`, and WMI. Nothing is sent anywhere by those paths.
- The Gemini Command Assistant sends your typed prompts to Google's Gemini API through `GeminiAssistantService`, whose source is not in this repository, so exactly what is transmitted (and how the API key is supplied) cannot be verified from this checkout. Prompts are sent only when you use that menu option; nothing runs without you selecting it.

---

## 🛠️ Building

**This repository does not build on its own.** `AutoCommand.Cli.csproj` contains a `ProjectReference` to an absolute path on the original development machine (`C:\Users\<user>\autocommand\AutoCommand.csproj`), and `Program.cs` imports `AutoCommand.Helpers`, `AutoCommand.Models` and `AutoCommand.Services` classes (`ServiceHelper`, `WanMiniportRemover`, `ProcessRunner`, `GeminiAssistantService`, `NetworkAdapterItem`) that are not in this repository. Restoring or compiling from a fresh clone will fail.

To work on it you need the private AutoCommand project next to it and the .NET 10 SDK (target: `net10.0-windows10.0.19041.0`, NuGet dependency: Spectre.Console 0.49.1); with that in place, `dotnet run --project AutoCommand.Cli.csproj` from an elevated shell is the intended entry point. There are no releases for this repository.

---

Copyright © 2026 Dan Park.
Released under the [Apache License 2.0](LICENSE).
Made with ❤️ in California.
