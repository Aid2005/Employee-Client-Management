using EmployeeClientManagement.Data;
using EmployeeClientManagement.Models;

namespace EmployeeClientManagement.Repositories;

public class ClientRepository : IRepository<Client>
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Client entity)
    {
        _context.Clients.Add(entity);
        _context.SaveChanges();
    }

    public List<Client> GetAll() => _context.Clients.ToList();

    public Client? GetById(int id) => _context.Clients.Find(id);

    public void Delete(Client entity)
    {
        _context.Clients.Remove(entity);
        _context.SaveChanges();
    }

    public void Update(Client entity)
    {
        _context.Clients.Update(entity);
        _context.SaveChanges();
    }
}