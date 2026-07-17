using Kabina.Abstraction.DTOs;
using Kabina.Abstraction.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kabina.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var response = await _authService.LoginAsync(dto);
        return Ok(response);
    }

    [HttpPost("register/household")]
    public async Task<IActionResult> RegisterHousehold([FromBody] RegisterHouseholdDto dto)
    {
        var response = await _authService.RegisterHouseholdAsync(dto);
        return Ok(response);
    }

    [HttpPost("register/collector")]
    public async Task<IActionResult> RegisterCollector([FromBody] RegisterCollectorDto dto)
    {
        var response = await _authService.RegisterCollectorAsync(dto);
        return Ok(response);
    }

    [HttpPost("register/buyer")]
    public async Task<IActionResult> RegisterBuyer([FromBody] RegisterBuyerDto dto)
    {
        var response = await _authService.RegisterBuyerAsync(dto);
        return Ok(response);
    }
}
