using Microsoft.EntityFrameworkCore;
using wprawka.Models;
namespace wprawka.Data;

public class HeroesContext : DbContext
{
    public HeroesContext(DbContextOptions<HeroesContext> options) : base(options)
    {}
    public DbSet<Hero> Heroes { get; set; }
    public DbSet<Team> Team { get; set; }
    public DbSet<Movie> Movie { get; set; }
    public DbSet<Equipment> Equipment { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hero>()
            .HasMany(h => h.Movies)
            .WithMany(m => m.Heroes);
    }
    
}