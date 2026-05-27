using System.ComponentModel.DataAnnotations;

namespace task08.DTOs.Requests;

public class CreatePcDto
{
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public double Weight { get; set; }

    [Required]
    public int Warranty { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [Required]
    public int Stock { get; set; }
}
