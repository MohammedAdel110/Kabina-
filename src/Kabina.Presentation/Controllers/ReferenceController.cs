using Kabina.Abstraction.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kabina.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReferenceController : ControllerBase
{
    private readonly IReferenceService _referenceService;

    public ReferenceController(IReferenceService referenceService)
    {
        _referenceService = referenceService;
    }

    [HttpGet("waste-categories")]
    public async Task<IActionResult> GetWasteCategories()
    {
        var result = await _referenceService.GetWasteCategoriesAsync();
        return Ok(result);
    }
}
