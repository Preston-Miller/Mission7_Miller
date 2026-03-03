namespace MissionAssignment6.Models;

using System.ComponentModel.DataAnnotations;

// Category (input), Title (input), Year (int) Director (input), Rating (Dropdown), Edited (True/False)(optional), Lent To (input)(optional), 
// Notes (input)(optional)(limited to 25 characters).
public class Movie
{
    public int MovieId { get; set; }
    public string? Category { get; set; }
    public string? Title { get; set; }
    public int Year { get; set; }
    public string? Director { get; set; }
    public bool Rating { get; set; }
    public bool Edited { get; set; }
    public string? LentTo { get; set; }
    [StringLength(25)]
    public string? Notes { get; set; }
}