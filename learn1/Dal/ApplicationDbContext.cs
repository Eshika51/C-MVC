using learn1.Models;
using Microsoft.EntityFrameworkCore;

namespace learn1.Dal;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext() { }
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {
    
    }

    public DbSet<StudentModel> students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StudentModel>().HasData(
            new StudentModel { Id = 1, Name="Kartikey"},
            new StudentModel { Id = 2, Name = "Anurag" },
            new StudentModel { Id = 3, Name = "Pankaj" },
            new StudentModel { Id = 4, Name = "Eshika" }
            );
    }
}
