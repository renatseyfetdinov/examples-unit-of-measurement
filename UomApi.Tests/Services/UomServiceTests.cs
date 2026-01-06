using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UomApi.Data;
using UomApi.Data.Entities;
using UomApi.Services;
using UomApi.Services.Models;

namespace UomApi.Tests.Services;

public class UomServiceTests : IDisposable
{
    private readonly UomDbContext _context;
    private readonly ILogger<UomService> _logger;
    private readonly UomService _service;

    public UomServiceTests()
    {
        var options = new DbContextOptionsBuilder<UomDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new UomDbContext(options);
        _logger = new LoggerFactory().CreateLogger<UomService>();
        _service = new UomService(_context, _logger);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllUoms_WhenNoFilter()
    {
        // Arrange
        var uom1 = new UnitOfMeasurement
        {
            Id = Guid.NewGuid(),
            Code = "KG",
            Name = "Kilogram",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var uom2 = new UnitOfMeasurement
        {
            Id = Guid.NewGuid(),
            Code = "MT",
            Name = "Metric Ton",
            IsActive = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.UnitOfMeasurements.AddRange(uom1, uom2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(u => u.Code == "KG");
        result.Should().Contain(u => u.Code == "MT");
    }

    [Fact]
    public async Task GetAllAsync_ShouldFilterByIsActive_WhenFilterProvided()
    {
        // Arrange
        var uom1 = new UnitOfMeasurement
        {
            Id = Guid.NewGuid(),
            Code = "KG",
            Name = "Kilogram",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var uom2 = new UnitOfMeasurement
        {
            Id = Guid.NewGuid(),
            Code = "MT",
            Name = "Metric Ton",
            IsActive = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.UnitOfMeasurements.AddRange(uom1, uom2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync(isActive: true);

        // Assert
        result.Should().HaveCount(1);
        result.Should().Contain(u => u.Code == "KG");
        result.Should().NotContain(u => u.Code == "MT");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnUom_WhenExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        var uom = new UnitOfMeasurement
        {
            Id = id,
            Code = "KG",
            Name = "Kilogram",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.UnitOfMeasurements.Add(uom);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(id);

        // Assert
        result.Should().NotBeNull();
        result!.Code.Should().Be("KG");
        result.Name.Should().Be("Kilogram");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        // Act
        var result = await _service.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateUom_WhenValid()
    {
        // Arrange
        var request = new CreateUnitOfMeasurementRequest
        {
            Code = "KG",
            Name = "Kilogram",
            IsActive = true
        };

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Code.Should().Be("KG");
        result.Name.Should().Be("Kilogram");
        result.IsActive.Should().BeTrue();
        result.Id.Should().NotBeEmpty();

        var saved = await _context.UnitOfMeasurements.FindAsync(result.Id);
        saved.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldConvertCodeToUppercase()
    {
        // Arrange
        var request = new CreateUnitOfMeasurementRequest
        {
            Code = "kg",
            Name = "Kilogram",
            IsActive = true
        };

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        result.Code.Should().Be("KG");
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenCodeExists()
    {
        // Arrange
        var existing = new UnitOfMeasurement
        {
            Id = Guid.NewGuid(),
            Code = "KG",
            Name = "Kilogram",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.UnitOfMeasurements.Add(existing);
        await _context.SaveChangesAsync();

        var request = new CreateUnitOfMeasurementRequest
        {
            Code = "KG",
            Name = "Another Kilogram",
            IsActive = true
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateUom_WhenExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        var uom = new UnitOfMeasurement
        {
            Id = id,
            Code = "KG",
            Name = "Kilogram",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.UnitOfMeasurements.Add(uom);
        await _context.SaveChangesAsync();

        var request = new UpdateUnitOfMeasurementRequest
        {
            Code = "MT",
            Name = "Metric Ton",
            IsActive = false
        };

        // Act
        var result = await _service.UpdateAsync(id, request);

        // Assert
        result.Should().NotBeNull();
        result!.Code.Should().Be("MT");
        result.Name.Should().Be("Metric Ton");
        result.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var request = new UpdateUnitOfMeasurementRequest
        {
            Code = "MT",
            Name = "Metric Ton",
            IsActive = true
        };

        // Act
        var result = await _service.UpdateAsync(Guid.NewGuid(), request);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenCodeExistsForDifferentUom()
    {
        // Arrange
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var uom1 = new UnitOfMeasurement
        {
            Id = id1,
            Code = "KG",
            Name = "Kilogram",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var uom2 = new UnitOfMeasurement
        {
            Id = id2,
            Code = "MT",
            Name = "Metric Ton",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.UnitOfMeasurements.AddRange(uom1, uom2);
        await _context.SaveChangesAsync();

        var request = new UpdateUnitOfMeasurementRequest
        {
            Code = "KG",
            Name = "Updated Metric Ton",
            IsActive = true
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(id2, request));
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        var uom = new UnitOfMeasurement
        {
            Id = id,
            Code = "KG",
            Name = "Kilogram",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.UnitOfMeasurements.Add(uom);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.DeleteAsync(id);

        // Assert
        result.Should().BeTrue();
        var deleted = await _context.UnitOfMeasurements.FindAsync(id);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenNotExists()
    {
        // Act
        var result = await _service.DeleteAsync(Guid.NewGuid());

        // Assert
        result.Should().BeFalse();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

