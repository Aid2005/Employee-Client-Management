using EmployeeClientManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeClientManagement.Date;

public class AppDbContext : DbContext
{
    public DbSet<Zaposlenik> Zaposlenici { get; set; } = null!;
    public DbSet<Klijent> Klijenti { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        SQLitePCL.Batteries.Init();
        optionsBuilder.UseSqlite("Data Source=evidencija.db");
    }
}