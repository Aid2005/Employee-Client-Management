using System;
using EmployeeClientManagement.Models;
using EmployeeClientManagement.Services;
using EmployeeClientManagement.Date;
using EmployeeClientManagement.Repositories;
namespace EmployeeClientManagement;

public class Program
{
    public static void Main()
    {
        using var context = new AppDbContext();
        var zaposlenikRepo = new ZaposlenikRepository(context);
        var klijentRepo = new KlijentRepository(context);
        var zaposlenikService = new ZaposlenikService(zaposlenikRepo);
        var klijentService = new KlijentService(klijentRepo);

        while (true)
        {
            Console.WriteLine("MENI:");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("[1] Prikaži sve zaposlenike");
            Console.WriteLine("[2] Dodaj zaposlenika");
        }
        
    }
}