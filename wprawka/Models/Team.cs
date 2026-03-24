using System.ComponentModel.DataAnnotations;
namespace wprawka.Models;

public class Team
{
    public  int Id { get; set; }

    [Required] [MaxLength(50)] public string Name { get; set; } = null!;
    public ICollection<Hero> Heroes { get; set; } = new List<Hero>();
    
}