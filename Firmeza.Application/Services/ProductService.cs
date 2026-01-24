using Firmeza.Application.Interfaces;
using Firmeza.Domain.Entities;

namespace Firmeza.Application.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Product>> GetProductsAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task CreateProductAsync(Product product)
    {
        return _repository.AddAsync(product);
    }

    public Task UpdateProductAsync(Product product)
    {
        return _repository.UpdateAsync(product);
    }
    public Task DeleteProductAsync(Guid id)
    {
        return _repository.DeleteAsync(id);
    }
    public Task<Product?> GetProductByIdAsync(Guid id)
    {
        return _repository.GetByIdAsync(id);
    }



}