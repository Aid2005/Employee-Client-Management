using System;
namespace EmployeeClientManagement.Models;

public class Zaposlenik : Osoba
{
    public string Pozicija { get; set; } = string.Empty;
    public int? GodineIskustva { get; set; }
    
    public (string Pozicija, int? GodineIskustva) DohvatiInfo()
    {
        return (Pozicija,GodineIskustva);
    }

    public override string ToString()
    {
        var iskustvo = GodineIskustva.HasValue ? $"{GodineIskustva} god." : "N/A";
        return $"Id: {Id}, Ime: {Ime}, Pozicija: {Pozicija}, Godine iskustva: {iskustvo}";
    }
}