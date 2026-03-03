using Microsoft.EntityFrameworkCore;
namespace MissionAssignment6.Models;

public class JoeHiltonContext : DbContext
{
    public JoeHiltonContext(DbContextOptions<JoeHiltonContext> options) : base(options) //Constructor
    {
    }
    
    public DbSet<Movie> Movies { get; set; }
}