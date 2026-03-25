using System.ComponentModel.DataAnnotations;
namespace wprawka.Models;

public class Equipment
{
    public int Id { get; set; }
    [Required] [MaxLength(100)] public string Name { get; set; } = null!;
    [MaxLength(50)] public string? Type { get; set; }
    
    public int HeroId { get; set; }
    public Hero Hero { get; set; } = null!;
}