using Microsoft.EntityFrameworkCore;
using TicTacToeCore.Data;
using TicTacToeCore.DTOs;
using TicTacToeCore.Models;

namespace TicTacToeCore.Services;

public class GameService : IGameService
{
    private readonly ApplicationDbContext _context;

    public GameService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GameBoardDto?> OpenGameAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return null;

        var game = new Game
        {
            Player1Id = userId,
            CurrentPlayerId = userId,
            Status = GameStatus.Open,
            Board = "000000000"
        };

        _context.Games.Add(game);
        await _context.SaveChangesAsync();

        return await GetGameBoardDtoAsync(game.Id);
    }

    public async Task<GameBoardDto?> JoinGameAsync(int gameId, int userId)
    {
        var game = await _context.Games
            .FirstOrDefaultAsync(g => g.Id == gameId);

        if (game == null || game.Status != GameStatus.Open || game.Player1Id == userId)
        {
            return null;
        }

        game.Player2Id = userId;
        game.Status = GameStatus.InProgress;
        game.CurrentPlayerId = game.Player1Id;

        await _context.SaveChangesAsync();

        return await GetGameBoardDtoAsync(game.Id);
    }

    public async Task<GameBoardDto?> GetGameBoardAsync(int gameId)
    {
        var game = await _context.Games
            .Include(g => g.Player1)
            .Include(g => g.Player2)
            .Include(g => g.Winner)
            .FirstOrDefaultAsync(g => g.Id == gameId);

        if (game == null) return null;

        return MapToGameBoardDto(game);
    }

    public async Task<GameBoardDto?> MakeMoveAsync(int gameId, int userId, MoveRequest request)
    {
        var game = await _context.Games
            .Include(g => g.Player1)
            .Include(g => g.Player2)
            .Include(g => g.Winner)
            .FirstOrDefaultAsync(g => g.Id == gameId);

        if (game == null || game.Status != GameStatus.InProgress)
        {
            return null;
        }

        if ((game.Player1Id != userId && game.Player2Id != userId) || game.Player2Id == null)
        {
            return null;
        }

        if (game.CurrentPlayerId != userId)
        {
            return null;
        }

        int index = (request.Row - 1) * 3 + (request.Column - 1);
        if (index < 0 || index >= 9 || game.Board[index] != '0')
        {
            return null;
        }

        char playerSymbol = game.Player1Id == userId ? '1' : '2';
        var boardArray = game.Board.ToCharArray();
        boardArray[index] = playerSymbol;
        game.Board = new string(boardArray);

        var move = new Move
        {
            GameId = gameId,
            PlayerId = userId,
            Row = request.Row,
            Column = request.Column
        };
        _context.Moves.Add(move);

        var winner = CheckWinner(game.Board);
        bool winnerJustSet = false;
        if (winner != null)
        {
            game.Status = GameStatus.Finished;
            game.WinnerId = winner == '1' ? game.Player1Id : game.Player2Id;
            winnerJustSet = true;
        }
        else if (game.Board.All(c => c != '0'))
        {
            game.Status = GameStatus.Finished;
        }
        else
        {
            game.CurrentPlayerId = game.CurrentPlayerId == game.Player1Id 
                ? game.Player2Id!.Value 
                : game.Player1Id;
        }

        await _context.SaveChangesAsync();

        if (winnerJustSet)
        {
            await _context.Entry(game).Reference(g => g.Winner).LoadAsync();
        }

        return MapToGameBoardDto(game);
    }

    private List<List<string>> FormatBoard(string boardString)
    {
        var board = new List<List<string>>();
        for (int row = 0; row < 3; row++)
        {
            var boardRow = new List<string>();
            for (int col = 0; col < 3; col++)
            {
                int index = row * 3 + col;
                char cell = boardString[index];
                boardRow.Add(cell switch
                {
                    '0' => "  ",
                    '1' => "X",
                    '2' => "O",
                    _ => "  "
                });
            }
            board.Add(boardRow);
        }
        return board;
    }

    private char? CheckWinner(string board)
    {
        for (int row = 0; row < 3; row++)
        {
            if (board[row * 3] != '0' && 
                board[row * 3] == board[row * 3 + 1] && 
                board[row * 3] == board[row * 3 + 2])
            {
                return board[row * 3];
            }
        }

        for (int col = 0; col < 3; col++)
        {
            if (board[col] != '0' && 
                board[col] == board[col + 3] && 
                board[col] == board[col + 6])
            {
                return board[col];
            }
        }

        if (board[0] != '0' && board[0] == board[4] && board[0] == board[8])
        {
            return board[0];
        }
        if (board[2] != '0' && board[2] == board[4] && board[2] == board[6])
        {
            return board[2];
        }

        return null;
    }

    public async Task<GameListResponse> GetGamesAsync(GetGamesQueryRequest request)
    {
        var query = _context.Games
            .Include(g => g.Player1)
            .Include(g => g.Player2)
            .Include(g => g.Winner)
            .AsQueryable();

        if (!string.IsNullOrEmpty(request.Username))
        {
            query = query.Where(g => 
                g.Player1.Username == request.Username || 
                (g.Player2 != null && g.Player2.Username == request.Username));
        }

        if (request.StartTimeBefore.HasValue)
        {
            query = query.Where(g => g.StartTime <= request.StartTimeBefore.Value);
        }

        if (request.StartTimeAfter.HasValue)
        {
            query = query.Where(g => g.StartTime >= request.StartTimeAfter.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(g => g.Status == request.Status.Value);
        }

        query = query.OrderByDescending(g => g.StartTime);

        var totalCount = await query.CountAsync();

        var games = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var gameDtos = games.Select(g => MapToGameBoardDto(g)).ToList();

        return new GameListResponse
        {
            Games = gameDtos,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    private async Task<GameBoardDto?> GetGameBoardDtoAsync(int gameId)
    {
        var game = await _context.Games
            .Include(g => g.Player1)
            .Include(g => g.Player2)
            .Include(g => g.Winner)
            .FirstOrDefaultAsync(g => g.Id == gameId);

        if (game == null) return null;

        return MapToGameBoardDto(game);
    }

    private GameBoardDto MapToGameBoardDto(Game game)
    {
        var formattedBoard = FormatBoard(game.Board);
        var currentPlayer = game.CurrentPlayerId == game.Player1Id 
            ? game.Player1.Username 
            : game.Player2?.Username;

        return new GameBoardDto
        {
            GameId = game.Id,
            Player1Username = game.Player1.Username,
            Player2Username = game.Player2?.Username,
            StartTime = game.StartTime,
            Status = game.Status.ToString(),
            WinnerUsername = game.Winner?.Username,
            CurrentPlayerUsername = currentPlayer,
            Board = game.Board,
            FormattedBoard = formattedBoard
        };
    }
}