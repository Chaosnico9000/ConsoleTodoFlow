# Contributing to ConsoleTodoFlow

Thank you for your interest in contributing to ConsoleTodoFlow! This document provides guidelines and instructions for contributing.

## Getting Started

1. **Fork the repository** on GitHub
2. **Clone your fork** locally:
   ```bash
   git clone https://github.com/yourusername/ConsoleTodoFlow.git
   cd ConsoleTodoFlow
   ```
3. **Add the upstream repository**:
   ```bash
   git remote add upstream https://github.com/originalowner/ConsoleTodoFlow.git
   ```

## Development Setup

### Prerequisites

- .NET 10 SDK or later
- A code editor (Visual Studio, VS Code, Rider, etc.)
- Git

### Building the Project

```bash
dotnet restore
dotnet build
```

### Running the Application

```bash
dotnet run
```

## Making Changes

### Branching Strategy

1. **Create a feature branch** from `main`:
   ```bash
   git checkout -b feature/your-feature-name
   ```
   
   Use branch naming conventions:
   - `feature/` - for new features
   - `bugfix/` - for bug fixes
   - `docs/` - for documentation updates
   - `refactor/` - for code refactoring

2. **Make your changes** with clear, focused commits

3. **Keep your branch updated**:
   ```bash
   git fetch upstream
   git rebase upstream/main
   ```

### Code Style

- Follow C# coding conventions
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Keep methods focused and concise
- Use nullable reference types appropriately

### Commit Messages

Write clear, descriptive commit messages:

```
Add task export functionality to JSON

- Implement JsonExporter class
- Add --export option to list command
- Update documentation
```

Format:
- First line: Brief summary (50 chars or less)
- Blank line
- Detailed description with bullet points if needed

## Testing

Before submitting:

1. **Build the project** without errors:
   ```bash
   dotnet build
   ```

2. **Test your changes** manually:
   - Run the application in both CLI and interactive modes
   - Test edge cases and error scenarios
   - Verify existing functionality still works

3. **Add tests** if applicable (when test infrastructure is available)

## Submitting a Pull Request

1. **Push your changes** to your fork:
   ```bash
   git push origin feature/your-feature-name
   ```

2. **Open a Pull Request** on GitHub with:
   - Clear title describing the change
   - Detailed description of what changed and why
   - Reference any related issues (e.g., "Fixes #123")
   - Screenshots or examples if UI changes are involved

3. **Respond to feedback**:
   - Be open to suggestions and constructive criticism
   - Make requested changes promptly
   - Push additional commits to your branch as needed

## Pull Request Checklist

Before submitting, ensure:

- [ ] Code builds without errors or warnings
- [ ] Changes are tested and working
- [ ] Code follows project style guidelines
- [ ] Commit messages are clear and descriptive
- [ ] Documentation is updated if needed
- [ ] No unnecessary files are included (bin/, obj/, etc.)

## Types of Contributions

### Bug Reports

- Use the GitHub issue tracker
- Describe the bug clearly with steps to reproduce
- Include your environment (OS, .NET version)
- Provide error messages or screenshots if applicable

### Feature Requests

- Open an issue to discuss the feature first
- Explain the use case and benefits
- Be open to alternative approaches

### Documentation

- Fix typos, improve clarity
- Add examples
- Update README for new features

### Code Contributions

- Implement new features
- Fix bugs
- Refactor and improve code quality
- Add tests (when framework is available)

## Code Review Process

1. A maintainer will review your PR
2. Feedback will be provided if changes are needed
3. Once approved, your PR will be merged
4. Your contribution will be credited in the release notes

## Questions?

- Open an issue for questions
- Check existing issues and documentation first
- Be patient and respectful

## License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

Thank you for contributing to ConsoleTodoFlow! ??
