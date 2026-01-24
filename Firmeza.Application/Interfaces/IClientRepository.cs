using Firmeza.Domain.Entities;

namespace Firmeza.Application.Interfaces;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync();
    Task AddAsync(Client client);
    Task UpdateAsync(Client client);
    Task DeleteAsync(Guid id);
    Task<Client?> GetByIdAsync(Guid id);

}