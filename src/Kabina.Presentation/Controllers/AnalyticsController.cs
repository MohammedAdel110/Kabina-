using Kabina.Abstraction.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kabina.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet("volumes/by-material")]
    public async Task<IActionResult> GetVolumeByMaterial()
    {
        var result = await _analyticsService.GetVolumeByMaterialAsync();
        return Ok(result);
    }
}
