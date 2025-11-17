using TicTacToeCore.DTOs;

namespace TicTacToeCore.Services;

public interface IUserService
{
    Task<UserProfileDto?> GetUserProfileAsync(string username);
}
