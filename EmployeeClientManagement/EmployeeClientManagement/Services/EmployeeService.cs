using EmployeeClientManagement.Models;
using EmployeeClientManagement.Repositories;

namespace EmployeeClientManagement.Services;

public class EmployeeService
{
    private readonly IRepository<Employee> _employeeRepository;

    public EmployeeService(IRepository<Employee> employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public List<Employee> GetAll()
    {
        return _employeeRepository.GetAll();
    }

    public Employee? GetById(int id)
    {
        return _employeeRepository.GetById(id);
    }

    public void Add(Employee employee)
    {
        if (string.IsNullOrWhiteSpace(employee.Name))
        {
            throw new ArgumentException("Employee name is required.");
        }
        _employeeRepository.Add(employee);
    }

    public void Update(Employee employee)
    {
        var existing = _employeeRepository.GetById(employee.Id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Employee with Id: {employee.Id} does not exist!");
        }
        _employeeRepository.Update(employee);
    }

    public void Delete(int id)
    {
        var existing = _employeeRepository.GetById(id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Employee with Id: {id} does not exist!");
        }
        _employeeRepository.Delete(existing);
    }
}