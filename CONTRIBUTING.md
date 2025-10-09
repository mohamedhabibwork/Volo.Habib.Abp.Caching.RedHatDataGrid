# Contributing to ABP Red Hat Data Grid Caching

First off, thank you for considering contributing to ABP Red Hat Data Grid Caching! 🎉

## Code of Conduct

This project adheres to a code of conduct. By participating, you are expected to uphold this code. Please report unacceptable behavior to the project maintainers.

## How Can I Contribute?

### Reporting Bugs

Before creating bug reports, please check the existing issues to avoid duplicates. When you create a bug report, include as many details as possible:

- **Use a clear and descriptive title**
- **Describe the exact steps to reproduce the problem**
- **Provide specific examples**
- **Describe the behavior you observed and what you expected**
- **Include logs and error messages**
- **Specify your environment:**
  - OS version
  - .NET version
  - ABP Framework version
  - Red Hat Data Grid version
  - Package version

### Suggesting Enhancements

Enhancement suggestions are tracked as GitHub issues. When creating an enhancement suggestion:

- **Use a clear and descriptive title**
- **Provide a detailed description of the suggested enhancement**
- **Explain why this enhancement would be useful**
- **Provide examples of how it would be used**

### Pull Requests

1. **Fork the repository** and create your branch from `main`
2. **Make your changes** following the coding standards
3. **Add tests** if you've added code that should be tested
4. **Ensure the test suite passes**
5. **Update documentation** as needed
6. **Write a good commit message**
7. **Submit a pull request**

## Development Setup

### Prerequisites

- .NET 8.0 SDK or later
- Docker (for running Red Hat Data Grid)
- Git
- Your favorite IDE (Visual Studio, Rider, VS Code)

### Setup Steps

1. **Clone the repository:**

```bash
git clone https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid.git
cd Volo.Habib.Abp.Caching.RedHatDataGrid
```

2. **Restore dependencies:**

```bash
dotnet restore
```

3. **Start Red Hat Data Grid:**

```bash
docker run -it -p 11222:11222 \
  -e USER=admin \
  -e PASS=password \
  quay.io/infinispan/server:15.0
```

4. **Build the project:**

```bash
dotnet build
```

5. **Run tests (when available):**

```bash
dotnet test
```

## Coding Standards

### C# Style Guide

- Follow [Microsoft's C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Keep methods small and focused
- Use async/await consistently

### Code Organization

- One class per file
- Organize using statements alphabetically
- Use `namespace` file-scoped declarations (C# 10+)
- Group related functionality together

### Example:

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;

namespace Volo.Habib.Abp.Caching.RedHatDataGrid;

/// <summary>
/// Description of what this class does
/// </summary>
public class MyClass : ITransientDependency
{
    private readonly ILogger<MyClass> _logger;

    public MyClass(ILogger<MyClass> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Description of what this method does
    /// </summary>
    /// <param name="parameter">Description of parameter</param>
    /// <returns>Description of return value</returns>
    public async Task<string> MyMethodAsync(string parameter)
    {
        // Implementation
        return await Task.FromResult(parameter);
    }
}
```

## Testing Guidelines

### Unit Tests

- Write unit tests for all new functionality
- Use descriptive test names: `MethodName_Scenario_ExpectedBehavior`
- Follow AAA pattern: Arrange, Act, Assert
- Mock external dependencies

### Integration Tests

- Test actual integration with Red Hat Data Grid
- Use test containers or Docker for Data Grid
- Clean up test data after tests

## Documentation

### Code Documentation

- Add XML documentation comments for all public APIs
- Include examples in documentation when helpful
- Keep documentation up to date with code changes

### User Documentation

- Update README.md for new features
- Add examples to Usage Examples
- Update CHANGELOG.md
- Create or update guides in `/docs` folder

## Commit Messages

Write clear and meaningful commit messages:

### Format:

```
<type>: <subject>

<body>

<footer>
```

### Types:

- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation changes
- `style`: Code style changes (formatting, etc.)
- `refactor`: Code refactoring
- `test`: Adding or updating tests
- `chore`: Maintenance tasks

### Examples:

```
feat: Add support for binary serialization

Added BinaryFormatter support for better performance with large objects.
This is optional and configurable via ContentType setting.

Closes #123
```

```
fix: Handle connection timeout properly

Fixed issue where connection timeouts weren't being caught properly,
causing application crashes instead of graceful degradation.

Fixes #456
```

## Pull Request Process

1. **Update the README.md** with details of changes if applicable
2. **Update the CHANGELOG.md** under "Unreleased" section
3. **Ensure all tests pass** and add new tests if needed
4. **Update documentation** for any changed functionality
5. **Request review** from maintainers
6. **Address review comments** promptly
7. **Squash commits** if requested before merge

## Release Process

For maintainers:

1. Update version in `.csproj` file
2. Update CHANGELOG.md with release date
3. Create a git tag: `git tag v1.x.x`
4. Push tag: `git push origin v1.x.x`
5. Build and publish to NuGet: `./publish.sh <API_KEY>`
6. Create GitHub release with changelog

## Questions?

Feel free to:
- Open an issue for questions
- Start a discussion in GitHub Discussions
- Contact the maintainers directly

## Attribution

This Contributing guide is adapted from open source contributing guidelines.

Thank you for contributing! 🙏

