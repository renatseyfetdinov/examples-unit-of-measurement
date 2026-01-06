using UomApi.Services.Models;

namespace UomApi.Services;

public interface IUomService
{
    Task<IEnumerable<UnitOfMeasurementDto>> GetAllAsync(bool? isActive = null);
    Task<UnitOfMeasurementDto?> GetByIdAsync(Guid id);
    Task<UnitOfMeasurementDto> CreateAsync(CreateUnitOfMeasurementRequest request);
    Task<UnitOfMeasurementDto?> UpdateAsync(Guid id, UpdateUnitOfMeasurementRequest request);
    Task<bool> DeleteAsync(Guid id);
}

