using EmployeeClientManagement.Models;
using EmployeeClientManagement.Repositories;

namespace EmployeeClientManagement.Services;

public class ClientService
{
    private readonly IRepository<Client> _clientRepository;

    // Using the interface here keeps the service decoupled from the concrete repository
    public ClientService(IRepository<Client> clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public List<Client> GetAll() => _clientRepository.GetAll();

    public Client? GetById(int id)
    {
        return _clientRepository.GetById(id);
    }

    public void Add(Client client)
    {
        if (string.IsNullOrWhiteSpace(client.Name))
        {
            throw new ArgumentException("Client name cannot be empty!");
        }
        _clientRepository.Add(client);
    }

    public void Update(Client client)
    {
        var existing = _clientRepository.GetById(client.Id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Client with Id: {client.Id} does not exist!");
        }
        _clientRepository.Update(client);
    }

    public void Delete(int id)
    {
        var existing = _clientRepository.GetById(id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Client with Id: {id} does not exist!");
        }
        _clientRepository.Delete(existing);
    }
}