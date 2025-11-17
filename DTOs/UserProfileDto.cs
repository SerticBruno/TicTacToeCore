namespace TicTacToeCore.DTOs;

public class UserProfileDto
{
    public string Username { get; set; } = string.Empty;
    public int GamesPlayed { get; set; }
    public double WinPercentage { get; set; }
}
