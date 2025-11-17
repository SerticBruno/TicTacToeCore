using System.ComponentModel.DataAnnotations;

namespace TicTacToeCore.DTOs;

public class MoveRequest
{
    [Required]
    [Range(1, 3)]
    public int Row { get; set; }

    [Required]
    [Range(1, 3)]
    public int Column { get; set; }
}