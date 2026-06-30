# Developer Guide

This guide describes how to setup, build, and debug the SafeCleaner codebase.

---

## 🛠️ Requirements

* **IDE:** Visual Studio 2022 (version 17.8+) or JetBrains Rider.
* **SDK:** .NET 8.0 SDK.
* **Platform:** Windows 10 or Windows 11 (tested on Windows 11).

---

## 🚀 Setting Up the Project

1. Install workloads:
   ```bash
   dotnet workload restore
   ```
2. Build solution dependencies:
   ```bash
   dotnet restore
   ```

---

## 🧪 Coding Standards

Please adhere to the following rules:
* Format code according to `.editorconfig` rules (use spaces, no tabs).
* Keep ViewModels stateless or register them as Singletons in `App.xaml.cs` if they hold shared scan results.
* All file/system scanning logic belongs in the `Scanners/` folder implementing `IScannerTarget`.
