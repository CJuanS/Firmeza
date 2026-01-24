using Firmeza.Domain.Entities;

namespace Firmeza.Application.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Guid id);
    Task<Product?> GetByIdAsync(Guid id);

}