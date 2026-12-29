using EmployeeClientManagement.Models;
using EmployeeClientManagement.Repositories;
namespace EmployeeClientManagement.Services;

public class ZaposlenikService
{
    private readonly IRepository<Zaposlenik> _zaposlenik;

    public ZaposlenikService(IRepository<Zaposlenik> zaposlenik)
    {
        _zaposlenik = zaposlenik;
    }

    public List<Zaposlenik> GetAll()
    {
        return _zaposlenik.GetAll();
    }

    public Zaposlenik? GetById(int id)
    {
        return _zaposlenik.GetById(id);
    }

    public void Add(Zaposlenik zaposlenik)
    {
        if (string.IsNullOrWhiteSpace(zaposlenik.Ime))
        {
            throw new ArgumentException("Ime zaposlenika je obavezno");
        }
        _zaposlenik.Add(zaposlenik);
    }

    public void Update(Zaposlenik zaposlenik)
    {
        var _postoji = _zaposlenik.GetById(zaposlenik.Id);
        if (_postoji == null)
        {
            throw new KeyNotFoundException($"Zaposlenik sa Id;{zaposlenik.Id} ne postoji!");
        }
        _zaposlenik.Update(zaposlenik);
    }

    public void Delete(int ID)
    {
        var _postoji = _zaposlenik.GetById(ID);
        if (_postoji == null)
        {
            throw new KeyNotFoundException($"Zaposlenik sa Id:{ID} ne postoji!");
        }

        _zaposlenik.Delete(_postoji);
    }
}