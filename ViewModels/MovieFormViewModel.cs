using System.ComponentModel.DataAnnotations;

namespace MissionAssignment6.ViewModels;

public class MovieFormViewModel
{
    public int MovieId { get; set; }

    public int? CategoryId { get; set; }

    [Required]
    public string? Title { get; set; }

    [Required]
    [Range(1888, int.MaxValue, ErrorMessage = "The year needs to be after 1887.")]
    public int? Year { get; set; }

    public string? Director { get; set; }

    public string? Rating { get; set; }

    [Required]
    public bool? Edited { get; set; }

    public string? LentTo { get; set; }

    [Required]
    public bool? CopiedToPlex { get; set; }

    [StringLength(25)]
    public string? Notes { get; set; }
}

