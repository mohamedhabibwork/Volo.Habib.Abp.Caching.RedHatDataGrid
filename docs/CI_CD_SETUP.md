# CI/CD Setup Guide

This document explains the Continuous Integration and Continuous Deployment (CI/CD) setup for the ABP Red Hat Data Grid Caching module.

## Overview

The project uses GitHub Actions for automated building, testing, and deployment. All workflows are located in `.github/workflows/`.

## Supported .NET Versions

The module is built and tested against multiple .NET versions:

- ✅ **.NET 6.0** (LTS)
- ✅ **.NET 7.0**
- ✅ **.NET 8.0** (LTS)
- ✅ **.NET 9.0**

The NuGet package contains binaries for all four target frameworks, and the appropriate version is automatically selected based on your application's target framework.

## GitHub Actions Workflows

### 1. CI Workflow (`ci.yml`)

**Purpose:** Continuous integration for all commits and pull requests

**Triggers:**
- Push to `main` or `develop` branches
- Pull requests to `main` or `develop` branches
- Manual trigger via workflow_dispatch

**Jobs:**

#### Build and Test
- **Matrix Strategy:** Tests on Ubuntu, Windows, and macOS
- **Target Frameworks:** .NET 6.0, 7.0, 8.0, 9.0
- **Actions:**
  - Checkout code
  - Setup .NET SDK
  - Restore dependencies
  - Build project
  - Run tests
  - Upload code coverage (Ubuntu + .NET 8.0 only)

#### Code Quality Analysis
- Runs on Ubuntu with .NET 8.0
- Verifies code formatting
- Performs static analysis

#### Package Creation
- Runs only on main branch pushes
- Creates NuGet package
- Uploads artifact for review

#### Integration Tests
- Starts Red Hat Data Grid (Infinispan) as a service
- Tests actual cache operations
- Verifies health checks and connectivity

**Badge:**
```markdown
[![CI](https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid/workflows/CI/badge.svg)](https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid/actions/workflows/ci.yml)
```

### 2. Release Workflow (`release.yml`)

**Purpose:** Automated package publishing to NuGet.org

**Triggers:**
- GitHub release published
- Manual trigger with version input

**Jobs:**

#### Build and Publish
- Updates version in project file
- Builds for all target frameworks
- Runs tests
- Creates NuGet package
- Publishes to NuGet.org
- Uploads artifacts

**Required Secrets:**
- `NUGET_API_KEY` - Your NuGet.org API key

**Usage:**

1. **Automatic (via Release):**
   ```bash
   git tag v1.0.0
   git push origin v1.0.0
   # Then create a GitHub release from this tag
   ```

2. **Manual:**
   - Go to Actions → Release workflow
   - Click "Run workflow"
   - Enter version number (e.g., 1.0.0)
   - Click "Run workflow" button

**Badge:**
```markdown
[![Release](https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid/workflows/Release/badge.svg)](https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid/actions/workflows/release.yml)
```

### 3. CodeQL Workflow (`codeql.yml`)

**Purpose:** Security and code quality scanning

**Triggers:**
- Push to `main` branch
- Pull requests to `main` branch
- Weekly schedule (every Monday at midnight)
- Manual trigger

**Features:**
- Scans for security vulnerabilities
- Detects code quality issues
- Uploads results to GitHub Security tab
- Supports C# language analysis

**Badge:**
```markdown
[![CodeQL](https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid/workflows/CodeQL/badge.svg)](https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid/actions/workflows/codeql.yml)
```

### 4. Stale Bot Workflow (`stale.yml`)

**Purpose:** Automated issue and PR management

**Triggers:**
- Daily at midnight UTC
- Manual trigger

**Behavior:**
- Marks issues/PRs as stale after 60 days of inactivity
- Closes stale items after 14 additional days
- Exempts items with labels: `pinned`, `security`, `enhancement`

## Dependabot Configuration

**Location:** `.github/dependabot.yml`

**Features:**
- Automatically updates NuGet packages (weekly on Mondays)
- Automatically updates GitHub Actions (weekly on Mondays)
- Creates pull requests with updates
- Labels PRs appropriately

## Setting Up for Your Repository

### Step 1: Fork or Clone

```bash
git clone https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid.git
cd Volo.Habib.Abp.Caching.RedHatDataGrid
```

### Step 2: Configure GitHub Secrets

Go to **Settings → Secrets and variables → Actions** and add:

1. **NUGET_API_KEY** (Required for publishing)
   - Get from: https://www.nuget.org/account/apikeys
   - Scope: Push new packages and package versions
   
2. **CODECOV_TOKEN** (Optional for code coverage)
   - Get from: https://codecov.io/

### Step 3: Enable GitHub Actions

1. Go to **Actions** tab in your repository
2. Click "I understand my workflows, go ahead and enable them"
3. Workflows will now run automatically on triggers

### Step 4: Configure Branch Protection

Recommended settings for `main` branch:

1. Go to **Settings → Branches → Branch protection rules**
2. Add rule for `main`:
   - ✅ Require pull request reviews before merging
   - ✅ Require status checks to pass before merging:
     - `Build and Test (ubuntu-latest, 6.0.x)`
     - `Build and Test (ubuntu-latest, 7.0.x)`
     - `Build and Test (ubuntu-latest, 8.0.x)`
     - `Build and Test (ubuntu-latest, 9.0.x)`
     - `Code Quality Analysis`
     - `Integration Tests`
   - ✅ Require branches to be up to date before merging
   - ✅ Require conversation resolution before merging
   - ✅ Include administrators (optional)

### Step 5: Update Badge URLs

In `README.md`, replace `yourusername` with your actual GitHub username:

```markdown
[![CI](https://github.com/YOUR_USERNAME/Volo.Habib.Abp.Caching.RedHatDataGrid/workflows/CI/badge.svg)](https://github.com/YOUR_USERNAME/Volo.Habib.Abp.Caching.RedHatDataGrid/actions/workflows/ci.yml)
```

## Local Development

### Build for All Frameworks

```bash
dotnet build RedHatDataGrid/Habib.Abp.Caching.RedHatDataGrid.csproj --configuration Release
```

### Build for Specific Framework

```bash
dotnet build RedHatDataGrid/Habib.Abp.Caching.RedHatDataGrid.csproj -f net8.0
```

### Create NuGet Package

```bash
dotnet pack RedHatDataGrid/Habib.Abp.Caching.RedHatDataGrid.csproj --configuration Release --output ./artifacts
```

### Test with Integration Tests

```bash
# Start Data Grid
docker run -it -p 11222:11222 -e USER=admin -e PASS=password quay.io/infinispan/server:15.2

# Run tests (in another terminal)
dotnet test --filter "Category=Integration"
```

## Troubleshooting

### Build Fails for Specific .NET Version

**Issue:** Project doesn't build for .NET 6.0 or 7.0

**Solution:**
1. Check package compatibility for older .NET versions
2. Use conditional compilation if needed:
   ```csharp
   #if NET6_0
       // .NET 6.0 specific code
   #elif NET8_0_OR_GREATER
       // .NET 8.0+ specific code
   #endif
   ```

### Integration Tests Timeout

**Issue:** Integration tests fail due to Data Grid startup timeout

**Solution:**
- Increase health check timeout in workflow
- Check Data Grid logs: `docker logs <container-id>`
- Verify network connectivity

### Release Workflow Fails

**Issue:** Cannot publish to NuGet.org

**Common causes:**
1. `NUGET_API_KEY` not configured or expired
2. Version conflict (version already exists)
3. Package validation errors

**Solution:**
1. Verify API key in GitHub Secrets
2. Ensure version is incremented
3. Check workflow logs for detailed errors

### CodeQL Scan Fails

**Issue:** CodeQL analysis fails or times out

**Solution:**
- Check if build succeeds first
- Increase timeout in workflow (currently 360 minutes)
- Review CodeQL logs for specific errors

## Monitoring

### View Workflow Runs

1. Go to **Actions** tab
2. Select workflow from sidebar
3. View run history and logs

### Check Test Results

1. Click on a workflow run
2. Expand job details
3. View test output and coverage reports

### Review Security Alerts

1. Go to **Security** tab
2. View CodeQL alerts
3. Review Dependabot alerts

## Best Practices

### Commit Messages

Use conventional commits:
```
feat: add new feature
fix: fix bug
docs: update documentation
chore: update dependencies
test: add tests
ci: update workflow
```

### Pull Requests

1. Ensure all CI checks pass
2. Request reviews from maintainers
3. Resolve all conversations
4. Keep PRs focused and small

### Releases

1. Update CHANGELOG.md
2. Update version in .csproj
3. Create git tag: `git tag v1.0.0`
4. Push tag: `git push origin v1.0.0`
5. Create GitHub release from tag
6. Workflow automatically publishes to NuGet

## Multi-Framework Considerations

### Package References

Some packages may not support all .NET versions. Use conditional package references:

```xml
<ItemGroup Condition="'$(TargetFramework)' == 'net6.0'">
  <PackageReference Include="SomePackage" Version="6.0.*" />
</ItemGroup>

<ItemGroup Condition="'$(TargetFramework)' == 'net8.0'">
  <PackageReference Include="SomePackage" Version="8.0.*" />
</ItemGroup>
```

### API Differences

Handle API differences between frameworks:

```csharp
#if NET6_0 || NET7_0
    // Older API
    using (var stream = new MemoryStream())
#else
    // Modern API with disposable patterns
    await using var stream = new MemoryStream()
#endif
```

## Resources

- [GitHub Actions Documentation](https://docs.github.com/en/actions)
- [.NET Multi-targeting](https://docs.microsoft.com/en-us/dotnet/standard/frameworks)
- [NuGet Package Publishing](https://docs.microsoft.com/en-us/nuget/nuget-org/publish-a-package)
- [CodeQL for .NET](https://codeql.github.com/docs/codeql-language-guides/codeql-for-csharp/)

## Support

For CI/CD issues:
1. Check workflow logs in Actions tab
2. Review this documentation
3. Open an issue with workflow run link
4. Contact maintainers

---

Last Updated: October 9, 2025

