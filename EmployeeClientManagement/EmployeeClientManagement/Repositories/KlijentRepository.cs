using EmployeeClientManagement.Date;
using EmployeeClientManagement.Models;
namespace EmployeeClientManagement.Repositories;

public class KlijentRepository : IRepository<Klijent>
{
    private readonly AppDbContext _context;

    public KlijentRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Klijent entity)
    {
        _context.Klijenti.Add(entity);
        _context.SaveChanges();
    }

    public List<Klijent> GetAll() => _context.Klijenti.ToList();

    public Klijent? GetById(int Id) => _context.Klijenti.Find(Id);

    public void Delete(Klijent entity)
    {
        _context.Klijenti.Remove(entity);
        _context.SaveChanges();
    }

    public void Update(Klijent entity)
    {
        _context.Klijenti.Update(entity);
        _context.SaveChanges();
    }
}
