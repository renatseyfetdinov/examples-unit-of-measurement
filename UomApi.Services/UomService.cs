using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UomApi.Data;
using UomApi.Data.Entities;
using UomApi.Services.Models;

namespace UomApi.Services;

public class UomService : IUomService
{
    private readonly UomDbContext _context;
    private readonly ILogger<UomService> _logger;

    public UomService(UomDbContext context, ILogger<UomService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<UnitOfMeasurementDto>> GetAllAsync(bool? isActive = null)
    {
        var query = _context.UnitOfMeasurements.AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(u => u.IsActive == isActive.Value);
        }

        var entities = await query.OrderBy(u => u.Code).ToListAsync();

        return entities.Select(MapToDto);
    }

    public async Task<UnitOfMeasurementDto?> GetByIdAsync(Guid id)
    {
        var entity = await _context.UnitOfMeasurements.FindAsync(id);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<UnitOfMeasurementDto> CreateAsync(CreateUnitOfMeasurementRequest request)
    {
        // Check for duplicate code
        var existing = await _context.UnitOfMeasurements
            .FirstOrDefaultAsync(u => u.Code == request.Code.ToUpperInvariant());

        if (existing != null)
        {
            throw new InvalidOperationException($"A unit of measurement with code '{request.Code}' already exists.");
        }

        var entity = new UnitOfMeasurement
        {
            Id = Guid.NewGuid(),
            Code = request.Code.ToUpperInvariant(),
            Name = request.Name,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.UnitOfMeasurements.Add(entity);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created unit of measurement with ID {Id} and code {Code}", entity.Id, entity.Code);

        return MapToDto(entity);
    }

    public async Task<UnitOfMeasurementDto?> UpdateAsync(Guid id, UpdateUnitOfMeasurementRequest request)
    {
        var entity = await _context.UnitOfMeasurements.FindAsync(id);
        if (entity == null)
        {
            return null;
        }

        // Check for duplicate code (excluding current entity)
        var existing = await _context.UnitOfMeasurements
            .FirstOrDefaultAsync(u => u.Code == request.Code.ToUpperInvariant() && u.Id != id);

        if (existing != null)
        {
            throw new InvalidOperationException($"A unit of measurement with code '{request.Code}' already exists.");
        }

        entity.Code = request.Code.ToUpperInvariant();
        entity.Name = request.Name;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated unit of measurement with ID {Id}", id);

        return MapToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _context.UnitOfMeasurements.FindAsync(id);
        if (entity == null)
        {
            return false;
        }

        _context.UnitOfMeasurements.Remove(entity);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted unit of measurement with ID {Id}", id);

        return true;
    }

    private static UnitOfMeasurementDto MapToDto(UnitOfMeasurement entity)
    {
        return new UnitOfMeasurementDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}

