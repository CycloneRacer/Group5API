using Group5API.Models;
using Microsoft.EntityFrameworkCore;

public class Group5APIContext(DbContextOptions<Group5APIContext> options) : DbContext(options)
{
    public DbSet<Group5API.Models.TeamMember> TeamMember { get; set; } = default!;
    public DbSet<Group5API.Models.Hobbies> Hobbies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
           modelBuilder.Entity<Hobbies>().HasData(
    new Hobbies { Id = 1, Name = "Marley", Description = "Placeholder", Category = "Placeholder", IsIndoor = true },
    new Hobbies { Id = 2, Name = "Claire", Description = "Placeholder", Category = "Placeholder", IsIndoor = true },
    new Hobbies { Id = 3, Name = "Kyle", Description = "Placeholder", Category = "Placeholder", IsIndoor = true },
    new Hobbies { Id = 4, Name = "Deshyah", Description = "Placeholder", Category = "Placeholder", IsIndoor = true }
        );

    }
}
