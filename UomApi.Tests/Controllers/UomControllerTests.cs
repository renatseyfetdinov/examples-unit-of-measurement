using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UomApi.Controllers;
using UomApi.Services;
using UomApi.Services.Models;

namespace UomApi.Tests.Controllers;

public class UomControllerTests
{
    private readonly Mock<IUomService> _mockService;
    private readonly Mock<ILogger<UomController>> _mockLogger;
    private readonly UomController _controller;

    public UomControllerTests()
    {
        _mockService = new Mock<IUomService>();
        _mockLogger = new Mock<ILogger<UomController>>();
        _controller = new UomController(_mockService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAll_ShouldReturnOk_WithUoms()
    {
        // Arrange
        var uoms = new List<UnitOfMeasurementDto>
        {
            new() { Id = Guid.NewGuid(), Code = "KG", Name = "Kilogram", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), Code = "MT", Name = "Metric Ton", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };
        _mockService.Setup(s => s.GetAllAsync(null)).ReturnsAsync(uoms);

        // Act
        var result = await _controller.GetAll(null);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUoms = okResult.Value.Should().BeAssignableTo<IEnumerable<UnitOfMeasurementDto>>().Subject;
        returnedUoms.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_ShouldReturnOk_WhenExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        var uom = new UnitOfMeasurementDto
        {
            Id = id,
            Code = "KG",
            Name = "Kilogram",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _mockService.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(uom);

        // Act
        var result = await _controller.GetById(id);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUom = okResult.Value.Should().BeOfType<UnitOfMeasurementDto>().Subject;
        returnedUom.Code.Should().Be("KG");
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenNotExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockService.Setup(s => s.GetByIdAsync(id)).ReturnsAsync((UnitOfMeasurementDto?)null);

        // Act
        var result = await _controller.GetById(id);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Create_ShouldReturnCreated_WhenValid()
    {
        // Arrange
        var request = new CreateUnitOfMeasurementRequest
        {
            Code = "KG",
            Name = "Kilogram",
            IsActive = true
        };
        var createdUom = new UnitOfMeasurementDto
        {
            Id = Guid.NewGuid(),
            Code = "KG",
            Name = "Kilogram",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _mockService.Setup(s => s.CreateAsync(request)).ReturnsAsync(createdUom);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(_controller.GetById));
    }

    [Fact]
    public async Task Create_ShouldReturnConflict_WhenCodeExists()
    {
        // Arrange
        var request = new CreateUnitOfMeasurementRequest
        {
            Code = "KG",
            Name = "Kilogram",
            IsActive = true
        };
        _mockService.Setup(s => s.CreateAsync(request))
            .ThrowsAsync(new InvalidOperationException("Code already exists"));

        // Act
        var result = await _controller.Create(request);

        // Assert
        result.Result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public async Task Update_ShouldReturnOk_WhenValid()
    {
        // Arrange
        var id = Guid.NewGuid();
        var request = new UpdateUnitOfMeasurementRequest
        {
            Code = "MT",
            Name = "Metric Ton",
            IsActive = true
        };
        var updatedUom = new UnitOfMeasurementDto
        {
            Id = id,
            Code = "MT",
            Name = "Metric Ton",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _mockService.Setup(s => s.UpdateAsync(id, request)).ReturnsAsync(updatedUom);

        // Act
        var result = await _controller.Update(id, request);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUom = okResult.Value.Should().BeOfType<UnitOfMeasurementDto>().Subject;
        returnedUom.Code.Should().Be("MT");
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenNotExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        var request = new UpdateUnitOfMeasurementRequest
        {
            Code = "MT",
            Name = "Metric Ton",
            IsActive = true
        };
        _mockService.Setup(s => s.UpdateAsync(id, request)).ReturnsAsync((UnitOfMeasurementDto?)null);

        // Act
        var result = await _controller.Update(id, request);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Delete_ShouldReturnNoContent_WhenExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(id)).ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(id);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_ShouldReturnNotFound_WhenNotExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(id)).ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(id);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }
}

