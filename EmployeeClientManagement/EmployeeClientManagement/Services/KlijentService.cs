using EmployeeClientManagement.Models;
using EmployeeClientManagement.Repositories;
namespace EmployeeClientManagement.Services;

public class KlijentService
{
    private readonly IRepository<Klijent> _klijentRepository;

    public KlijentService(IRepository<Klijent> klijent)
    {
        _klijentRepository = klijent;
    }
    
    public List<Klijent> GetAll() => _klijentRepository.GetAll();

    public Klijent? GetById(int id)
    {
        return _klijentRepository.GetById(id);
    }

    public void Add(Klijent klijent)
    {
        if (string.IsNullOrWhiteSpace(klijent.Ime))
        {
            throw new ArgumentException("Ime ne smije bit prazno!");
        }
        _klijentRepository.Add(klijent);
    }

    public void Update(Klijent klijent)
    {
        var _postoji = _klijentRepository.GetById(klijent.Id);
        if (_postoji == null)
        {
            throw new KeyNotFoundException($"Klijent sa Id:{klijent.Id} ne postoji!");
        }
        _klijentRepository.Update(klijent);
    }

    public void Delete(int ID)
    {
        var _postoji = _klijentRepository.GetById(ID);
        if (_postoji == null)
        {
            throw new KeyNotFoundException($"Klijent sa Id:{ID} ne postoji!");
        }
        _klijentRepository.Delete(_postoji);
    }
}
