using System;
namespace EmployeeClientManagement.Models;

public class Klijent : Osoba
{
    public string NazivKompanije { get; set; } = string.Empty;
    public string? Email { get; set; }

    public static Dictionary<int, Klijent> KlijentiUMemoriji { get; } = new();

    public static Klijent? NadjiId(int ID)
    {
        return KlijentiUMemoriji.TryGetValue(ID, out var klijent) ? klijent : null;
    }

    public override string ToString()
    {
        return $"Id: {Id}, Naziv kompanije: {NazivKompanije}, Email: {Email ?? "N/A"}";
    }
}