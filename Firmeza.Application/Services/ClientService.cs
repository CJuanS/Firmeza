using Firmeza.Application.Interfaces;
using Firmeza.Domain.Entities;

namespace Firmeza.Application.Services;

public class ClientService
{
    private readonly IClientRepository _repository;

    public ClientService(IClientRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Client>> GetClientsAsync()
        => _repository.GetAllAsync();

    public Task CreateClientAsync(Client client)
        => _repository.AddAsync(client);

    public Task UpdateClientAsync(Client client)
        => _repository.UpdateAsync(client);

    public Task DeleteClientAsync(Guid id)
        => _repository.DeleteAsync(id);
    public Task<Client?> GetClientByIdAsync(Guid id)
    {
        return _repository.GetByIdAsync(id);
    }

}