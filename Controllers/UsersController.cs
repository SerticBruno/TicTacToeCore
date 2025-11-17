using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicTacToeCore.DTOs;
using TicTacToeCore.Services;

namespace TicTacToeCore.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("{username}/profile")]
    public async Task<ActionResult<UserProfileDto>> GetUserProfile(string username)
    {
        var profile = await _userService.GetUserProfileAsync(username);
        if (profile == null)
        {
            return NotFound(new { message = "Korisnik nije pronaden." });
        }

        return Ok(profile);
    }
}
