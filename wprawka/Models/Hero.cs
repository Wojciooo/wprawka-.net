using System.ComponentModel.DataAnnotations;
namespace wprawka.Models;

public class Hero
{
    public int Id { get; set; }
    
    [Required] [MaxLength(100)] public string name { get; set; } = null!;
    [MaxLength(50)] public string? FirstName { get; set; }
    [MaxLength(50)] public string? LastName { get; set; }
    
    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    public ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

}