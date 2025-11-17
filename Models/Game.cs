namespace TicTacToeCore.Models;

public enum GameStatus
{
    Open = 0,
    InProgress = 1,
    Finished = 2
}

public class Game
{
    public int Id { get; set; }
    public int Player1Id { get; set; }
    public int? Player2Id { get; set; }
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public GameStatus Status { get; set; } = GameStatus.Open;
    public int? WinnerId { get; set; }
    public int CurrentPlayerId { get; set; }

    public User Player1 { get; set; } = null!;
    public User? Player2 { get; set; }
    public User? Winner { get; set; }
    public ICollection<Move> Moves { get; set; } = new List<Move>();

    // 0 = empty, 1 = Player1 (X), 2 = Player2 (O)
    public string Board { get; set; } = "000000000";
}
