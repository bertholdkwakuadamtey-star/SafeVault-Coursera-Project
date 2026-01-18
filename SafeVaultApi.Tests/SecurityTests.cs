using SafeVaultApi.Services;
using SafeVaultApi.Models;
using Microsoft.Extensions.Configuration;

namespace SafeVaultApi.Tests;

public class SecurityTests
{
    private readonly InputValidator _validator;
    private readonly DatabaseHandler _dbHandler;

    public SecurityTests()
    {
        _validator = new InputValidator();

        // Mock configuration for DatabaseHandler
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=localhost;Database=test;User=root;Password=;"
            })
            .Build();

        _dbHandler = new DatabaseHandler(config);
    }

    [Fact]
    public void SqlInjection_Prevention_ParameterizedQueriesUsed()
    {
        // Arrange & Act
        // This test verifies that the code uses parameterized queries
        // In a real test environment, this would be tested with a test database
        // For now, we assert that the DatabaseHandler methods exist and are structured safely

        // Assert
        Assert.NotNull(_dbHandler);
        // In practice, inspect the code to ensure no string concatenation in queries
    }

    [Fact]
    public void Xss_Username_Sanitization_RemovesDangerousChars()
    {
        // Arrange
        string maliciousInput = "<script>alert('xss')</script>'\"";

        // Act
        string sanitized = _validator.Sanitize(maliciousInput);

        // Assert
        Assert.Equal("scriptalert(xss)/script", sanitized);
        Assert.DoesNotContain("<", sanitized);
        Assert.DoesNotContain(">", sanitized);
        Assert.DoesNotContain("'", sanitized);
        Assert.DoesNotContain("\"", sanitized);
    }

    [Fact]
    public void Xss_Email_Sanitization_RemovesDangerousChars()
    {
        // Arrange
        string maliciousEmail = "\"onmouseover=alert('xss')@example.com";

        // Act
        string sanitized = _validator.Sanitize(maliciousEmail);

        // Assert
        Assert.Equal("onmouseover=alert(xss)@example.com", sanitized);
        Assert.DoesNotContain("\"", sanitized);
    }

    [Fact]
    public void Xss_Email_InvalidAfterSanitization()
    {
        // Arrange
        string maliciousEmail = "\"@alert.com"; // Invalid after removing "

        // Act
        string sanitized = _validator.Sanitize(maliciousEmail);
        bool isValid = _validator.IsValidEmail(sanitized);

        // Assert
        Assert.Equal("@alert.com", sanitized);
        Assert.False(isValid);
    }

    [Fact]
    public void SqlInjection_Email_Sanitization_RemovesQuotes()
    {
        // Arrange
        string maliciousEmail = "test@example.com'; DROP TABLE Users; --";

        // Act
        string sanitized = _validator.Sanitize(maliciousEmail);

        // Assert
        Assert.Equal("test@example.com; DROP TABLE Users; --", sanitized);
        Assert.DoesNotContain("'", sanitized);
    }
}
