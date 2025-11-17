using TicTacToeCore.DTOs;

namespace TicTacToeCore.Services;

public interface IGameService
{
    Task<GameBoardDto?> OpenGameAsync(int userId);
    Task<GameBoardDto?> JoinGameAsync(int gameId, int userId);
    Task<GameBoardDto?> GetGameBoardAsync(int gameId);
    Task<GameBoardDto?> MakeMoveAsync(int gameId, int userId, MoveRequest request);
    Task<GameListResponse> GetGamesAsync(GetGamesQueryRequest request);
}