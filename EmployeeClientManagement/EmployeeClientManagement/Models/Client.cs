using System;

namespace EmployeeClientManagement.Models;

public class Client : Person
{
    public string CompanyName { get; set; } = string.Empty;
    public string? Email { get; set; }

    // Kept from the earlier in-memory version for quick lookup by ID
    public static Dictionary<int, Client> ClientsInMemory { get; } = new();

    public static Client? FindById(int id)
    {
        return ClientsInMemory.TryGetValue(id, out var client) ? client : null;
    }

    public override string ToString()
    {
        return $"Id: {Id}, Company Name: {CompanyName}, Email: {Email ?? "N/A"}";
    }
}