using Kabina.Abstraction.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kabina.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HouseholdController : ControllerBase
{
    private readonly IHouseholdService _householdService;

    public HouseholdController(IHouseholdService householdService)
    {
        _householdService = householdService;
    }

    [HttpGet("{householdId:guid}/impact")]
    public async Task<IActionResult> GetHouseholdImpact(Guid householdId)
    {
        var result = await _householdService.GetHouseholdImpactAsync(householdId);
        return Ok(result);
    }
}
