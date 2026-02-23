using ITAssetTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Equipment> Equipments { get; set; }
    public DbSet<Assignment> Assignments { get; set; }
}