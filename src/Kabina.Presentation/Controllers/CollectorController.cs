using Kabina.Abstraction.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kabina.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CollectorController : ControllerBase
{
    private readonly ICollectorService _collectorService;

    public CollectorController(ICollectorService collectorService)
    {
        _collectorService = collectorService;
    }

    [HttpGet("{collectorId:guid}/earnings")]
    public async Task<IActionResult> GetCollectorEarnings(Guid collectorId)
    {
        var result = await _collectorService.GetCollectorEarningsAsync(collectorId);
        return Ok(result);
    }

    [HttpGet("{collectorId:guid}/reviews")]
    public async Task<IActionResult> GetCollectorReviews(Guid collectorId)
    {
        var result = await _collectorService.GetCollectorReviewsAsync(collectorId);
        return Ok(result);
    }
}
