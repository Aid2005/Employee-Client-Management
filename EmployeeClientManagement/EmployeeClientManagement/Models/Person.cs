using System;

namespace EmployeeClientManagement.Models;

// Base class shared by both employees and clients so we don't repeat Id and Name
public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}