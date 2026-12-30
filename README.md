# Employee & Client Management System

A clean, modular .NET 10 console application for managing employee and client records. Built with **Entity Framework Core** and **SQLite**, the project follows a layered architecture separating data models, persistence, business logic, and user interaction.

## Features

- **Employee Management:** View all employees, add new employees (with optional years of experience), and delete records by ID.
- **Client Management:** View all clients, add new clients (with optional email address), and delete records by ID.
- **Input Validation & Error Handling:** Graceful handling of invalid IDs, empty required fields, and missing database records via `try/catch` and service-layer validation.
- **Persistent Storage:** Automatic connection to a local SQLite database (`management.db`) located in the project root.

## Tech Stack

- **.NET 10** (C#)
- **Entity Framework Core**
- **SQLite**

## Project Structure

```text
EmployeeClientManagement/
├── Data/
│   └── AppDbContext.cs         # EF Core DbContext and SQLite configuration
├── Migrations/                 # EF Core database migrations
├── Models/
│   ├── Person.cs               # Base entity (Id, Name)
│   ├── Employee.cs             # Inherits Person (Position, YearsOfExperience)
│   └── Client.cs               # Inherits Person (CompanyName, Email)
├── Repositories/
│   ├── IRepository.cs          # Generic CRUD repository interface
│   ├── EmployeeRepository.cs   # Employee data access implementation
│   └── ClientRepository.cs     # Client data access implementation
├── Services/
│   ├── EmployeeService.cs      # Employee business logic and validation
│   └── ClientService.cs        # Client business logic and validation
├── management.db               # Local SQLite database
└── Program.cs                  # Interactive console menu entry point
