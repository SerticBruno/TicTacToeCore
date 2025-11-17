using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicTacToeCore.DTOs;
using TicTacToeCore.Extensions;
using TicTacToeCore.Services;

namespace TicTacToeCore.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GamesController : ControllerBase
{
    private readonly IGameService _gameService;

    public GamesController(IGameService gameService)
    {
        _gameService = gameService;
    }

    [HttpGet]
    public async Task<ActionResult<GameListResponse>> GetGames([FromQuery] GetGamesQueryRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _gameService.GetGamesAsync(request);

        return Ok(result);
    }

    [HttpPost("open")]
    public async Task<ActionResult<GameBoardDto>> OpenGame()
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var game = await _gameService.OpenGameAsync(userId.Value);
        if (game == null)
        {
            return BadRequest(new { message = "Neuspjesno otvaranje igre." });
        }

        return Ok(game);
    }

    [HttpPost("{gameId}/join")]
    public async Task<ActionResult<GameBoardDto>> JoinGame(int gameId)
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var game = await _gameService.JoinGameAsync(gameId, userId.Value);
        if (game == null)
        {
            return BadRequest(new { message = "Ne mozete se pridruziti ovoj igri." });
        }

        return Ok(game);
    }

    [HttpGet("{gameId}/board")]
    public async Task<ActionResult<GameBoardDto>> GetGameBoard(int gameId)
    {
        var board = await _gameService.GetGameBoardAsync(gameId);
        if (board == null)
        {
            return NotFound(new { message = "Igra nije pronadena." });
        }

        return Ok(board);
    }

    [HttpPost("{gameId}/move")]
    public async Task<ActionResult<GameBoardDto>> MakeMove(int gameId, [FromBody] MoveRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = User.GetUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var board = await _gameService.MakeMoveAsync(gameId, userId.Value, request);
        if (board == null)
        {
            return BadRequest(new { message = "Provjerite je li vas red i je li polje slobodno." });
        }

        return Ok(board);
    }
}