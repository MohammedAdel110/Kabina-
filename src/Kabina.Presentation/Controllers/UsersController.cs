using Kabina.Abstraction.DTOs;
using Kabina.Abstraction.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kabina.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Microsoft.AspNetCore.Authorization.Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        var user = await _userService.CreateUserAsync(dto);
        return CreatedAtAction(nameof(CreateUser), new { id = user.Id }, user);
    }

    [HttpPost("{id:guid}/phones")]
    public async Task<IActionResult> AddPhoneNumber(Guid id, [FromBody] AddPhoneNumberDto dto)
    {
        var phone = await _userService.AddPhoneNumberAsync(id, dto);
        return Ok(phone);
    }
}
