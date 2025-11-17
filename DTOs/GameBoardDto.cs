using System.Text.Json.Serialization;

namespace TicTacToeCore.DTOs;

public class GameBoardDto
{
    public int GameId { get; set; }
    public string Player1Username { get; set; } = string.Empty;
    public string? Player2Username { get; set; }
    public DateTime StartTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? WinnerUsername { get; set; }
    public string? CurrentPlayerUsername { get; set; }

    public string Board { get; set; } = string.Empty;

    [JsonConverter(typeof(TicTacToeBoardConverter))]
    public List<List<string>> FormattedBoard { get; set; } = new();
}