using Microsoft.EntityFrameworkCore;
using TicTacToeCore.Data;
using TicTacToeCore.DTOs;
using TicTacToeCore.Models;

namespace TicTacToeCore.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserProfileDto?> GetUserProfileAsync(string username)
    {
        var user = await GetUserByUsernameAsync(username);

        if (user == null) 
            return null;

        var gamesPlayed = await GetGamesPlayedCountAsync(user.Id);
        var wins = await GetWinsCountAsync(user.Id);
        var winPercentage = CalculateWinPercentage(wins, gamesPlayed);

        return new UserProfileDto
        {
            Username = user.Username,
            GamesPlayed = gamesPlayed,
            WinPercentage = Math.Round(winPercentage, 2)
        };
    }

    private async Task<User?> GetUserByUsernameAsync(string username)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    private async Task<int> GetGamesPlayedCountAsync(int userId)
    {
        return await _context.Games
            .Where(g => g.Status == GameStatus.Finished && 
                       (g.Player1Id == userId || g.Player2Id == userId))
            .CountAsync();
    }

    private async Task<int> GetWinsCountAsync(int userId)
    {
        return await _context.Games
            .Where(g => g.Status == GameStatus.Finished && 
                       g.WinnerId == userId &&
                       (g.Player1Id == userId || g.Player2Id == userId))
            .CountAsync();
    }

    private static double CalculateWinPercentage(int wins, int gamesPlayed)
    {
        return gamesPlayed > 0 
            ? (double)wins / gamesPlayed * 100 
            : 0;
    }
}