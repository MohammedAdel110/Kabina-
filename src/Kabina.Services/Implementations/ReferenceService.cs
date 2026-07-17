using Kabina.Abstraction.DTOs;
using Kabina.Abstraction.Services;
using Kabina.Domain.Contracts;

namespace Kabina.Services.Implementations;

public class ReferenceService : IReferenceService
{
    private readonly IUnitOfWork _uow;

    public ReferenceService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<WasteCategoryDto>> GetWasteCategoriesAsync(CancellationToken ct = default)
    {
        var categories = await _uow.WasteCategories.ListAllAsync(ct);
        return categories.Select(c => new WasteCategoryDto(
            c.Id,
            c.Code,
            c.NameEn,
            c.NameAr,
            null,
            null
        ));
    }
}
