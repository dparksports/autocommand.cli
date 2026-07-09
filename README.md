# 🛡️ AutoCommand

> **Comprehensive Windows Perimeter Security Hardening & AI-Powered Command Assistant**

AutoCommand is a high-performance .NET 10 console application designed to lock down hidden, vulnerable, or latent network endpoints and hardware debugging paths on Windows systems. It provides systems administrators and security-conscious users with an active dashboard for auditing and mitigating exposures while leveraging an embedded **Gemini AI Command Assistant** for intelligent, secure terminal orchestration.

---

## 📊 System Hardening Overview

The following infographic illustrates how AutoCommand audits the local system, targets common vulnerabilities (VPN backdoors, ghost hotspots, kernel debug networks), and secures your perimeter:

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

    %% Gemini Integration
    subgraph Local Intelligent Guidance
        B -->|Interactive Shell| J[🤖 Gemini AI Assistant]
        J -->|Safe Prompt Analysis| K[📝 Terminal Command Synthesizer]
    end

    %% Success Terminal Node
    G & H & I --> L[🟢 System Perimeter: SECURED]
    K -->|Validated Output| L

    %% Styles and Colors
    style A fill:#1e1e2e,stroke:#313244,stroke-width:2px,color:#cdd6f4
    style B fill:#313244,stroke:#45475a,stroke-width:2px,color:#cdd6f4
    style L fill:#a6e3a1,stroke:#a6e3a1,stroke-width:3px,color:#11111b
    style J fill:#b4befe,stroke:#b4befe,stroke-width:2px,color:#11111b
    style C fill:#f9e2af,stroke:#f9e2af,stroke-width:2px,color:#11111b
```

---

## ✨ Key Features

- **🔒 SSTP VPN Backdoor Audit & Block**: Turn off active SSTP/VPN listeners and purge vulnerable miniport adapters dynamically.
- **📶 WiFi Direct Ghost Hotspot Removal**: Detect and deactivate hidden virtual adapters that let devices spin up phantom hotspots behind your firewall.
- **🔌 Kernel Debug Mode (KDNET) Hardening**: Inspect kernel network debug states (`KDNIC`) and block hardware debugging ports from leaking low-level memory.
- **🧹 WAN Miniport Deep Clean**: Trigger complete Miniport stack uninstalls and rebuilds to wipe corrupted or stubborn latent interfaces.
- **🤖 Gemini AI Command Assistant**: Integrate local and remote AI context safely inside the console. Use natural language to diagnose errors, synthesize CLI instructions, or automate manual configurations securely.
- **🎨 Spectre.Console Interface**: A modern, colorful CLI console featuring live statuses, automatic dependency reports, and system adapter inventory grids.

---

## ⚡ Quick Start

### 📋 Prerequisites
- **Operating System**: Windows 10, Windows 11, or Windows Server.
- **Permissions**: Administrative privileges are strictly required to adjust kernel debug states or virtual hardware adapters.
- **Framework**: [.NET 10.0 SDK](https://dotnet.microsoft.com/download)

### 🚀 Running the Console

1. Open **PowerShell** or **Command Prompt** as **Administrator**.
2. Run the executable or build from the repository root:
   ```bash
   dotnet run --project AutoCommand.Cli.csproj
   ```

---

## 🛠️ CLI Dashboard & Commands

When launched, AutoCommand spins up an interactive grid containing current risk indicators:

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

### Options Menu:
- **`Toggle SSTP VPN Service & Miniports`**: Turns off the active service and locks Down miniport adapters.
- **`Toggle WiFi Direct Ghost Hotspots`**: Disables direct hosted network virtual adapters.
- **`Uninstall WiFi Direct Adapter`**: Safely purges physical or virtual WiFi Direct interfaces.
- **`Toggle Kernel Debug Mode (KDNET)`**: Switches Windows kernel debugger network interfaces off or on.
- **`Run Complete WAN Miniport Cleanup`**: Executes full physical network port diagnostic cleanses.
- **`Gemini AI Command Assistant`**: Boots the intelligent conversation model to generate secure system commands.

---

## 📄 License

This project is licensed under the **Apache License 2.0** - see the [LICENSE](LICENSE) file for details.

```text
Copyright 2026 AutoCommand Contributors

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0
```
