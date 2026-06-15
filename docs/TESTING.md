# Testing Guide

## Overview
This project includes comprehensive unit and integration tests using xUnit, Moq, and FluentAssertions.

## Test Project Structure

```
ProviderAssignmentStarter.Tests/
├── Unit/
│   ├── Services/          # Service layer tests
│   ├── Repositories/      # Repository layer tests
│   └── Controllers/       # Controller action tests
├── Integration/           # End-to-end tests
├── TestData/             # Test data builders
└── Fixtures/             # Test setup/fixtures
```

## Running Tests

### Run all tests
```powershell
dotnet test
```

### Run specific test project
```powershell
dotnet test ProviderAssignmentStarter.Tests
```

### Run tests with specific filter
```powershell
dotnet test --filter "ProviderServiceTests"
```

### Run with verbose output
```powershell
dotnet test --verbosity detailed
```

## Code Coverage

### Generate coverage report locally
```powershell
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover
```

### View coverage report
Coverage reports are generated in:
- `ProviderAssignmentStarter.Tests/coverage.opencover.xml` (raw data)

### Using ReportGenerator to create HTML report
```powershell
# Install ReportGenerator (one-time)
dotnet tool install -g dotnet-reportgenerator-globaltool

# Generate HTML report
reportgenerator -reports:coverage.opencover.xml -targetdir:CoverageReport -reporttypes:Html
```

Then open `CoverageReport/index.html` in a browser to view the coverage details.

## Test Categories

### Unit Tests

#### Services
- **ProviderServiceTests**: Tests all CRUD operations and business logic
  - CreateAsync validation tests
  - GetAllAsync, GetAllActiveAsync tests
  - UpdateAsync and SoftDeleteAsync tests
  - SearchByNameAsync tests

- **LicenseServiceTests**: Tests license operations
  - CreateAsync with validation
  - GetByProviderIdAsync tests
  - GetExpiredLicensesAsync tests

#### Controllers
- **ProviderControllerTests**: Tests all Provider controller actions
  - Index, Details, Create, Edit, Delete (GET and POST)
  - Error handling and redirects

- **LicenseControllerTests**: Tests all License controller actions
  - Index, Details, Create, Edit, Delete (GET and POST)
  - Provider modal integration

#### Repositories
- Tests for data access layer queries
- Test in-memory database behavior
- Soft delete functionality

### Integration Tests
- End-to-end workflow tests
- Multiple service interactions
- Database transaction tests

## Test Data Builders

Test data builders provide fluent API for creating test objects:

```csharp
// Using builder pattern
var provider = new ProviderTestDataBuilder()
    .WithName("Test Provider")
    .WithCounty("Test County")
    .WithStatus("Active")
    .Build();

// Or use predefined builders
var activeProvider = ProviderTestDataBuilder.CreateActive();
var deletedProvider = ProviderTestDataBuilder.CreateDeleted();
```

## Mocking Strategy

### Service Tests
- Mock repositories to isolate service logic
- Test validation and business rules
- Verify correct repository calls

### Controller Tests
- Mock services to isolate controller actions
- Mock logger
- Test action results and redirects

### Repository Tests
- Use in-memory EF Core database
- Test actual query logic
- Avoid mocking to test real data access

## Best Practices

1. **Test Names**: Use descriptive names following pattern: `MethodName_ShouldExpectedBehavior_WhenCondition`
2. **Arrange-Act-Assert**: Structure tests with clear sections
3. **One assertion per test**: Each test should verify one behavior
4. **Use FluentAssertions**: For readable assertions
5. **Mock external dependencies**: Keep tests isolated
6. **Test edge cases**: Empty lists, null values, exceptions
7. **Keep tests fast**: Use in-memory databases, avoid I/O

## Coverage Targets

| Component | Target | Priority |
|-----------|--------|----------|
| Services  | 80-90% | High     |
| Repositories | 70-80% | High |
| Controllers | 60-70% | Medium   |
| Models | 50% | Low |
| **Overall** | **70-80%** | **High** |

## CI/CD Integration

Tests automatically run on:
- Every push to `main` or `develop` branches
- Every pull request
- Coverage reports are generated and uploaded to Codecov

### GitHub Actions Workflow
See `.github/workflows/test-and-coverage.yml` for the workflow configuration.

## Debugging Tests

### In Visual Studio
1. Set breakpoint in test
2. Right-click test → Debug Selected Tests
3. Step through code

### In VS Code
1. Install C# extension
2. Add breakpoint
3. Press F5 to start debugging

### In CLI
```powershell
dotnet test --diag "C:\Logs\diag.log"
```

## Troubleshooting

### Tests not running
- Ensure .NET 8.0 SDK is installed: `dotnet --version`
- Check test project references: `dotnet list ProviderAssignmentStarter.Tests reference`

### Coverage not generated
- Install coverlet: `dotnet add ProviderAssignmentStarter.Tests package coverlet.collector`
- Ensure CollectCoverage property is set

### Tests timeout
- Increase timeout: `dotnet test --logger "console;verbosity=normal" --diag "diag.log"`
- Check for deadlocks or async issues

## Resources

- [xUnit Documentation](https://xunit.net/)
- [Moq Documentation](https://github.com/moq/moq4)
- [FluentAssertions](https://fluentassertions.com/)
- [MS Testing Best Practices](https://docs.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
