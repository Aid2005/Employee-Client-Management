using EmployeeClientManagement.Date;
using EmployeeClientManagement.Models;

namespace EmployeeClientManagement.Repositories;

public class ZaposlenikRepository : IRepository<Zaposlenik>
{
    private readonly AppDbContext _context;

    public ZaposlenikRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Zaposlenik entity)
    {
        _context.Zaposlenici.Add(entity);
        _context.SaveChanges();
    }

    public List<Zaposlenik> GetAll() => _context.Zaposlenici.ToList();

    public Zaposlenik? GetById(int id) => _context.Zaposlenici.Find(id);

    public void Delete(Zaposlenik entity)
    {
        _context.Zaposlenici.Remove(entity);
        _context.SaveChanges();
    }

    public void Update(Zaposlenik entity)
    {
        _context.Zaposlenici.Update(entity);
        _context.SaveChanges();
    }
}