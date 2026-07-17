using Kabina.Abstraction.DTOs;

namespace Kabina.Abstraction.Services;

public interface IAnalyticsService
{
    Task<IEnumerable<VolumeByMaterialDto>> GetVolumeByMaterialAsync(CancellationToken ct = default);
}
