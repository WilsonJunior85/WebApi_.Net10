using ApiClientePedido.Data;
using ApiClientePedido.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiClientePedido.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ClienteModel>> GetAllAsync()
    {
       return await _context.Clientes.Include(p => p.Pedidos).ToListAsync();
    }

    public async Task<ClienteModel?> GetByIdAsync(int id)
    {
        return await _context.Clientes.Include(p => p.Pedidos).FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddAsync(ClienteModel cliente)
    {
        await _context.Clientes.AddAsync(cliente);
    }

    public Task UpdateAsync(ClienteModel cliente)
    {
        _context.Clientes.Update(cliente);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(ClienteModel cliente)
    {
        _context.Clientes.Remove(cliente);
        return Task.CompletedTask;
    }
       
    public async Task<bool> SaveAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }

    
}

