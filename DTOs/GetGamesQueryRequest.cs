using System.ComponentModel.DataAnnotations;
using TicTacToeCore.Models;

namespace TicTacToeCore.DTOs;

public class GetGamesQueryRequest
{
    [Range(1, 10)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public string? Username { get; set; }

    public DateTime? StartTimeBefore { get; set; }

    public DateTime? StartTimeAfter { get; set; }

    public GameStatus? Status { get; set; }
}