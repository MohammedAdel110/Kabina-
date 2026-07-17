using Kabina.Abstraction.DTOs;
using Kabina.Abstraction.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kabina.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Microsoft.AspNetCore.Authorization.Authorize]
public class MarketplaceController : ControllerBase
{
    private readonly IMarketplaceService _marketplaceService;

    public MarketplaceController(IMarketplaceService marketplaceService)
    {
        _marketplaceService = marketplaceService;
    }

    [HttpPost("requests/household/{householdId:guid}")]
    public async Task<IActionResult> CreatePickupRequest(Guid householdId, [FromBody] CreatePickupRequestDto dto)
    {
        var request = await _marketplaceService.CreatePickupRequestAsync(householdId, dto);
        return Ok(request);
    }

    [HttpPost("listings/collector/{collectorId:guid}")]
    public async Task<IActionResult> CreateMaterialListing(Guid collectorId, [FromBody] CreateMaterialListingDto dto)
    {
        var listing = await _marketplaceService.CreateMaterialListingAsync(collectorId, dto);
        return Ok(listing);
    }
}
