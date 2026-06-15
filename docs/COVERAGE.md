# Code Coverage Report

## Coverage Overview

This document describes the code coverage strategy and how to interpret coverage reports.

## What is Code Coverage?

Code coverage measures the percentage of source code lines executed during testing. It helps identify untested code paths and potential quality issues.

### Coverage Metrics

| Metric | Definition | Target |
|--------|-----------|--------|
| **Line Coverage** | Percentage of code lines executed | 70-80% |
| **Branch Coverage** | Percentage of conditional branches executed | 65-75% |
| **Method Coverage** | Percentage of methods called | 80-90% |
| **Type Coverage** | Percentage of classes/types tested | 75-85% |

## Coverage by Component

### ProviderService
**Target: 85%**
- [x] GetAllAsync
- [x] GetAllActiveAsync
- [x] GetByIdAsync
- [x] GetByIdWithLicensesAsync
- [x] CreateAsync (with validation)
- [x] UpdateAsync
- [x] SoftDeleteAsync
- [x] SearchByNameAsync

### LicenseService
**Target: 85%**
- [x] GetAllAsync
- [x] GetByIdAsync
- [x] GetByProviderIdAsync
- [x] GetExpiredLicensesAsync
- [x] CreateAsync (with validation)
- [x] UpdateAsync
- [x] SoftDeleteAsync

### ProviderController
**Target: 75%**
- [x] Index (GET)
- [x] Details (GET)
- [x] Create (GET & POST)
- [x] Edit (GET & POST)
- [x] Delete (GET & POST)
- [x] Error handling

### LicenseController
**Target: 75%**
- [x] Index (GET)
- [x] Details (GET)
- [x] Create (GET & POST)
- [x] Edit (GET & POST)
- [x] Delete (GET & POST)

### ProviderRepository
**Target: 70%**
- [x] Add/Update/Delete operations
- [x] Query methods (GetAllActive, SearchByName)
- [x] Soft delete tracking

### LicenseRepository
**Target: 70%**
- [x] CRUD operations
- [x] GetByProviderId query
- [x] GetExpiredLicenses query
- [x] LicenseNumberExists validation

## Generating Coverage Reports

### Local Development

1. **Run tests with coverage collection**
   ```powershell
   dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover
   ```

2. **Generate HTML report**
   ```powershell
   reportgenerator -reports:coverage.opencover.xml -targetdir:CoverageReport -reporttypes:Html
   ```

3. **View report**
   - Open `CoverageReport/index.html` in browser
   - Navigate through coverage details by class

### Continuous Integration

- Reports are automatically generated on each push
- Results uploaded to [Codecov](https://codecov.io)
- Coverage badges available for README

## Interpreting Coverage Reports

### Green (80%+)
- Good coverage
- Most code paths tested
- Continue maintaining

### Yellow (60-80%)
- Acceptable coverage
- Consider adding tests for critical paths
- Review untested code

### Red (<60%)
- Poor coverage
- Add tests for critical functionality
- Address before merging

## Coverage Exclusions

Code that can be excluded from coverage:

```csharp
[ExcludeFromCodeCoverage]
public class ExcludedCode
{
    // This code won't be counted in coverage
}
```

Reasons for exclusion:
- Auto-generated code
- Entity Framework migrations
- Configuration code
- UI-only code (Views)

## Improving Coverage

### Steps to Increase Coverage

1. **Identify gaps**
   - Review coverage report
   - Find red/yellow areas

2. **Analyze untested paths**
   - Edge cases
   - Error conditions
   - Boundary values

3. **Add targeted tests**
   - Test edge cases
   - Test error paths
   - Test all branches

4. **Verify improvements**
   - Re-run tests
   - Check updated report

### Example: Increasing Service Coverage

```csharp
// Before: Only happy path tested
[Fact]
public async Task CreateAsync_ShouldCreateProvider()
{
    var provider = new Provider { ProviderName = "Test", County = "County" };
    // ... test
}

// After: Added error case coverage
[Fact]
public async Task CreateAsync_ShouldThrowException_WhenNameIsNull()
{
    var provider = new Provider { ProviderName = null!, County = "County" };
    // ... test exception
}
```

## Coverage Monitoring

### Metrics Dashboard
- GitHub Actions workflow generates coverage on each commit
- Coverage trend visible in commits/PRs
- Codecov integration provides historical tracking

### Setting Coverage Thresholds

Configure minimum coverage in:
- `.editorconfig` - IDE settings
- `azure-pipelines.yml` - CI/CD settings
- `sonarqube-project.properties` - Quality gate

## Tools Used

| Tool | Purpose |
|------|---------|
| **coverlet** | Coverage data collection |
| **ReportGenerator** | HTML report generation |
| **Codecov** | Coverage tracking & badges |
| **xUnit** | Test framework |

## Common Issues

### Low Coverage for Specific Component

**Problem**: Service coverage is only 40%

**Solution**:
1. Check which methods are untested
2. Add unit tests for missing methods
3. Add edge case tests
4. Verify mocks are set up correctly

### Coverage Not Generated

**Problem**: No coverage.opencover.xml file

**Solution**:
```powershell
# Install coverlet
dotnet add ProviderAssignmentStarter.Tests package coverlet.collector

# Re-run tests
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover
```

## Next Steps

- Review [TESTING.md](./TESTING.md) for running tests
- Check individual test files for detailed test cases
- Set up Codecov for automatic tracking
- Configure code review checks based on coverage

## References

- [Coverlet Documentation](https://github.com/coverlet-coverage/coverlet)
- [ReportGenerator](https://github.com/danielpalme/ReportGenerator)
- [Code Coverage Best Practices](https://en.wikipedia.org/wiki/Code_coverage)
