using System.ComponentModel.DataAnnotations;
using FluentAssertions;
using UomApi.Services.Models;

namespace UomApi.Tests.Models;

public class ValidationTests
{
    [Fact]
    public void CreateUnitOfMeasurementRequest_ShouldRequireCode()
    {
        // Arrange
        var request = new CreateUnitOfMeasurementRequest
        {
            Name = "Kilogram",
            IsActive = true
        };

        // Act
        var results = ValidateModel(request);

        // Assert
        results.Should().Contain(r => r.MemberNames.Contains("Code"));
    }

    [Fact]
    public void CreateUnitOfMeasurementRequest_ShouldRequireName()
    {
        // Arrange
        var request = new CreateUnitOfMeasurementRequest
        {
            Code = "KG",
            IsActive = true
        };

        // Act
        var results = ValidateModel(request);

        // Assert
        results.Should().Contain(r => r.MemberNames.Contains("Name"));
    }

    [Fact]
    public void CreateUnitOfMeasurementRequest_ShouldValidateCodePattern()
    {
        // Arrange
        var request = new CreateUnitOfMeasurementRequest
        {
            Code = "kg-lowercase",
            Name = "Kilogram",
            IsActive = true
        };

        // Act
        var results = ValidateModel(request);

        // Assert
        results.Should().Contain(r => r.MemberNames.Contains("Code"));
    }

    [Fact]
    public void CreateUnitOfMeasurementRequest_ShouldAcceptValidCode()
    {
        // Arrange
        var request = new CreateUnitOfMeasurementRequest
        {
            Code = "KG_123",
            Name = "Kilogram",
            IsActive = true
        };

        // Act
        var results = ValidateModel(request);

        // Assert
        results.Should().NotContain(r => r.MemberNames.Contains("Code"));
    }

    [Fact]
    public void UpdateUnitOfMeasurementRequest_ShouldRequireAllFields()
    {
        // Arrange
        var request = new UpdateUnitOfMeasurementRequest
        {
            Code = "KG"
        };

        // Act
        var results = ValidateModel(request);

        // Assert
        results.Should().Contain(r => r.MemberNames.Contains("Name"));
        results.Should().Contain(r => r.MemberNames.Contains("IsActive"));
    }

    private static IList<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, ctx, validationResults, true);
        return validationResults;
    }
}

