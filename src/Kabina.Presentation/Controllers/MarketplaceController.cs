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

    [HttpPost("requests/{requestId:guid}/claim/{collectorId:guid}")]
    public async Task<IActionResult> ClaimPickupRequest(Guid requestId, Guid collectorId, [FromBody] ClaimPickupRequestDto dto)
    {
        var result = await _marketplaceService.ClaimPickupRequestAsync(requestId, collectorId, dto);
        return Ok(result);
    }

    [HttpPost("listings/{listingId:guid}/bids/{buyerId:guid}")]
    public async Task<IActionResult> PlaceBid(Guid listingId, Guid buyerId, [FromBody] PlaceBidDto dto)
    {
        await _marketplaceService.PlaceBidAsync(listingId, buyerId, dto);
        return Ok(new { Message = "Bid placed successfully" });
    }

    [HttpGet("requests/pending")]
    public async Task<IActionResult> GetPendingPickupRequests([FromQuery] Kabina.Shared.Utilities.PaginationFilter filter)
    {
        var result = await _marketplaceService.GetPendingPickupRequestsAsync(filter);
        return Ok(result);
    }

    [HttpGet("listings/available")]
    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    public async Task<IActionResult> GetAvailableListings([FromQuery] int? wasteCategoryId, [FromQuery] Kabina.Shared.Utilities.PaginationFilter filter)
    {
        var result = await _marketplaceService.GetAvailableListingsAsync(wasteCategoryId, filter);
        return Ok(result);
    }

    [HttpPost("jobs/{jobId:guid}/complete")]
    public async Task<IActionResult> CompleteJob(Guid jobId, [FromBody] CompleteJobDto dto)
    {
        await _marketplaceService.CompleteJobAsync(jobId, dto);
        return Ok(new { Message = "Job completed successfully." });
    }

    [HttpPost("listings/{listingId:guid}/bids/{bidId:guid}/accept/{collectorId:guid}")]
    public async Task<IActionResult> AcceptBid(Guid listingId, Guid bidId, Guid collectorId)
    {
        await _marketplaceService.AcceptBidAsync(listingId, bidId, collectorId);
        return Ok(new { Message = "Bid accepted and transaction created." });
    }

    [HttpPost("jobs/{jobId:guid}/ratings/{householdId:guid}")]
    public async Task<IActionResult> LeaveRating(Guid jobId, Guid householdId, [FromBody] LeaveRatingDto dto)
    {
        await _marketplaceService.LeaveRatingAsync(jobId, householdId, dto);
        return Ok(new { Message = "Rating submitted successfully." });
    }
}
