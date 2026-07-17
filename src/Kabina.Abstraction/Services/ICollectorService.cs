using Kabina.Abstraction.DTOs;

namespace Kabina.Abstraction.Services;

public interface ICollectorService
{
    Task<CollectorEarningsDto> GetCollectorEarningsAsync(Guid collectorId, CancellationToken ct = default);
    Task<CollectorReviewSummaryDto> GetCollectorReviewsAsync(Guid collectorId, CancellationToken ct = default);
}
