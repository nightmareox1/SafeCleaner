# Architecture Guide

SafeCleaner is structured as a clean .NET 8 WPF desktop application following the MVVM (Model-View-ViewModel) architectural pattern and utilizing Dependency Injection (DI) hosted by `Microsoft.Extensions.Hosting`.

---

## 🏗️ Structure Overview

```
SafeCleaner/
│
├── src/SafeCleaner/
│   ├── Constants/       # SafePaths, AppConstants, Whitelist configurations
│   ├── Helpers/         # SafeFileOperations, FileSizeFormatter
│   ├── Models/          # AppSettings, ScanResult, StartupAppItem models
│   ├── Scanners/        # IScannerTarget scanners (sequential directory size scans)
│   ├── Services/        # Storage, Settings, History, Navigation, and Logging services
│   ├── ViewModels/      # MVVM ViewModels (Mvvm CommunityToolkit observable objects)
│   └── Views/           # WPF XAML Views & Pages (MainWindow, AnalyzePage, etc.)
│
└── tests/SafeCleaner.Tests/
    └── Unit tests for safety validation, formatting, and ViewModels
```

---

## 🔒 Safety Validation Workflow

To guarantee zero accidental file deletion, all operations evaluate paths against a strict validation engine.

1. **Path Normalization:** Paths are fully expanded and canonicalized to resolve relative markers or symbolic links.
2. **Forbidden Folders List:** Checks the path against a strict list of critical directories (e.g. `System32`, `Desktop`, `My Documents`).
3. **Whitelist Matches:** Ensures the folder matches one of the explicitly registered temporary paths (e.g. `%TEMP%`, `%LOCALAPPDATA%\Google\Chrome\User Data\Default\Cache`).
