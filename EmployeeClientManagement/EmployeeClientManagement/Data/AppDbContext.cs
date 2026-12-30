using System.IO;
using EmployeeClientManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeClientManagement.Data;

public class AppDbContext : DbContext
{
    public DbSet<Employee> Employees { get; set; } = null!;
    public DbSet<Client> Clients { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        SQLitePCL.Batteries.Init();

        // Point to the database in the project root instead of bin/Debug
        var dbPath = Path.Combine(AppContext.BaseDirectory, "../../../management.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }
}