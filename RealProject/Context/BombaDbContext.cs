using Microsoft.EntityFrameworkCore;
using RealProject.Models;

namespace RealProject.Context;

public class BombaDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=STHQ0124-01;Initial Catalog=BombaAcademy;User ID=admin;Password=admin;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
    }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Student> Students { get; set; }
}
