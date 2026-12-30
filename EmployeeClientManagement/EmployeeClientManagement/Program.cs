using System;
using EmployeeClientManagement.Models;
using EmployeeClientManagement.Services;
using EmployeeClientManagement.Data;
using EmployeeClientManagement.Repositories;

namespace EmployeeClientManagement;

public class Program
{
    public static void Main()
    {
        // Wire up the database context, repositories, and services
        using var context = new AppDbContext();
        var employeeRepo = new EmployeeRepository(context);
        var clientRepo = new ClientRepository(context);
        var employeeService = new EmployeeService(employeeRepo);
        var clientService = new ClientService(clientRepo);

        while (true)
        {
            Console.WriteLine("\nMENU:");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("[1] Show all employees");
            Console.WriteLine("[2] Add employee");
            Console.WriteLine("[3] Delete employee");
            Console.WriteLine("[4] Show all clients");
            Console.WriteLine("[5] Add client");
            Console.WriteLine("[6] Delete client");
            Console.WriteLine("[7] Exit");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Choice: ");
            string? menu = Console.ReadLine();

            try
            {
                switch (menu)
                {
                    case "1":
                        var employees = employeeService.GetAll();
                        if (employees.Count == 0)
                        {
                            Console.WriteLine("No employees found in the database.");
                        }
                        else
                        {
                            employees.ForEach(e => Console.WriteLine(e));
                        }
                        break;

                    case "2":
                        Console.Write("Name: ");
                        var empName = Console.ReadLine() ?? "";
                        Console.Write("Position: ");
                        var empPosition = Console.ReadLine() ?? "";
                        Console.Write("Years of experience (press Enter to skip): ");
                        var expInput = Console.ReadLine() ?? "";
                        int? yearsOfExperience = int.TryParse(expInput, out var y) ? y : null;

                        employeeService.Add(new Employee
                        {
                            Name = empName,
                            Position = empPosition,
                            YearsOfExperience = yearsOfExperience
                        });
                        Console.WriteLine($"Employee '{empName}' has been added!");
                        break;

                    case "3":
                        Console.Write("Enter the ID of the employee to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int empId))
                        {
                            employeeService.Delete(empId);
                            Console.WriteLine($"Employee with ID {empId} has been deleted!");
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID format!");
                        }
                        break;

                    case "4":
                        var clients = clientService.GetAll();
                        if (clients.Count == 0)
                        {
                            Console.WriteLine("No clients found in the database.");
                        }
                        else
                        {
                            clients.ForEach(c => Console.WriteLine(c));
                        }
                        break;

                    case "5":
                        Console.Write("Contact Name: ");
                        var clientName = Console.ReadLine() ?? "";
                        Console.Write("Company Name: ");
                        var companyName = Console.ReadLine() ?? "";
                        Console.Write("Email (press Enter to skip): ");
                        var emailInput = Console.ReadLine();
                        var email = string.IsNullOrWhiteSpace(emailInput) ? null : emailInput;

                        clientService.Add(new Client
                        {
                            Name = clientName,
                            CompanyName = companyName,
                            Email = email
                        });
                        Console.WriteLine($"Client '{clientName}' has been added!");
                        break;

                    case "6":
                        Console.Write("Enter the ID of the client to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int clientId))
                        {
                            clientService.Delete(clientId);
                            Console.WriteLine($"Client with ID {clientId} has been deleted!");
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID format!");
                        }
                        break;

                    case "7":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Please enter a valid option!");
                        break;
                }
            }
            catch (Exception ex)
            {
                // Catch validation and not-found errors from the service layer cleanly
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}