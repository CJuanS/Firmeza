using Firmeza.Application.Interfaces;
using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly ApplicationDbContext _context;

    public ClientRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Client>> GetAllAsync()
        => _context.Clients.AsNoTracking().ToListAsync();

    public async Task AddAsync(Client client)
    {
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Client client)
    {
        _context.Clients.Update(client);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null) return;

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
    }
    public Task<Client?> GetByIdAsync(Guid id)
    {
        return _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

}