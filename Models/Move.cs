namespace TicTacToeCore.Models;

public class Move
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public int PlayerId { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
    public DateTime PlayedAt { get; set; } = DateTime.UtcNow;

    public Game Game { get; set; } = null!;
    public User Player { get; set; } = null!;
}