using Kabina.Abstraction.DTOs;
using Kabina.Abstraction.Services;
using Kabina.Domain.Contracts;

namespace Kabina.Services.Implementations;

public class AnalyticsService : IAnalyticsService
{
    private readonly IUnitOfWork _uow;

    public AnalyticsService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<VolumeByMaterialDto>> GetVolumeByMaterialAsync(CancellationToken ct = default)
    {
        var jobStatuses = await _uow.JobStatuses.ListAllAsync(ct);
        var completedStatus = jobStatuses.First(s => s.Code == "COMPLETED");

        var jobs = await _uow.Jobs.ListAllAsync(ct);
        var completedJobs = jobs.Where(j => j.JobStatusId == completedStatus.Id).ToList();

        var pickupRequestItems = await _uow.PickupRequestItems.ListAllAsync(ct);
        var categories = await _uow.WasteCategories.ListAllAsync(ct);

        // Group by category manually (in production, use IQueryable and SQL GroupBy)
        var results = new List<VolumeByMaterialDto>();

        foreach (var category in categories)
        {
            var categoryRequestsIds = pickupRequestItems
                .Where(r => r.WasteCategoryId == category.Id)
                .Select(r => r.PickupRequestId)
                .ToHashSet();

            var categoryJobs = completedJobs
                .Where(j => categoryRequestsIds.Contains(j.PickupRequestId))
                .ToList();

            var totalWeight = categoryJobs.Sum(j => j.ActualWeightKg ?? 0m);

            if (totalWeight > 0)
            {
                results.Add(new VolumeByMaterialDto(category.Code, category.NameEn, totalWeight));
            }
        }

        return results.OrderByDescending(r => r.TotalWeightKg);
    }
}
