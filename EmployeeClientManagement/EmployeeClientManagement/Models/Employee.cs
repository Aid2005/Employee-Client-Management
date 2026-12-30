using System;

namespace EmployeeClientManagement.Models;

public class Employee : Person
{
    public string Position { get; set; } = string.Empty;

    // Nullable because we don't always have experience info
    public int? YearsOfExperience { get; set; }

    public (string Position, int? YearsOfExperience) GetInfo()
    {
        return (Position, YearsOfExperience);
    }

    public override string ToString()
    {
        var experience = YearsOfExperience.HasValue ? $"{YearsOfExperience} yrs" : "N/A";
        return $"Id: {Id}, Name: {Name}, Position: {Position}, Years of experience: {experience}";
    }
}