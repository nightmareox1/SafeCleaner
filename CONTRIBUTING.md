# Contributing to SafeCleaner

Thank you for your interest in contributing to SafeCleaner! We welcome issues and pull requests from the community.

---

## Code of Conduct
By participating in this project, you agree to abide by our [Code of Conduct](CODE_OF_CONDUCT.md).

---

## How to Contribute

### 1. Reporting Bugs
* Search existing issues to ensure the bug hasn't been reported yet.
* Use the **Bug Report** template to open a new issue.
* Provide clear reproduction steps, logs from `%APPDATA%\SafeCleaner\logs`, and your Windows 11 build details.

### 2. Suggesting Features
* Open a discussion or a **Feature Request** issue describing the goal and design of your proposed feature.

### 3. Pull Requests
* Fork the repository and create a new feature branch:
  ```bash
  git checkout -b feature/your-awesome-feature
  ```
* Ensure your code complies with formatting rules specified in `.editorconfig`.
* Add unit tests in `tests/SafeCleaner.Tests/` verifying your changes.
* Run the tests to verify everything passes:
  ```bash
  dotnet test
  ```
* Open a Pull Request referencing the issue you are addressing.
