using Kabina.Abstraction.DTOs;

namespace Kabina.Abstraction.Services;

public interface IReferenceService
{
    Task<IEnumerable<WasteCategoryDto>> GetWasteCategoriesAsync(CancellationToken ct = default);
}
