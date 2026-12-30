using EmployeeClientManagement.Data;
using EmployeeClientManagement.Models;

namespace EmployeeClientManagement.Repositories;

public class EmployeeRepository : IRepository<Employee>
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Employee entity)
    {
        _context.Employees.Add(entity);
        _context.SaveChanges();
    }

    public List<Employee> GetAll() => _context.Employees.ToList();

    public Employee? GetById(int id) => _context.Employees.Find(id);

    public void Delete(Employee entity)
    {
        _context.Employees.Remove(entity);
        _context.SaveChanges();
    }

    public void Update(Employee entity)
    {
        _context.Employees.Update(entity);
        _context.SaveChanges();
    }
}