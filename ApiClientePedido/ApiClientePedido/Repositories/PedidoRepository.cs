using ApiClientePedido.Data;
using ApiClientePedido.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiClientePedido.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<PedidoModel>> GetAllAsync()
        {
            return await _context.Pedidos.Include(c => c.Cliente).ToListAsync();
        }


        public async Task<PedidoModel?> GetByIdAsync(int id)
        {
            return await _context.Pedidos.Include(c => c.Cliente).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(PedidoModel PedidoCliente)
        {
            bool clienteExists = _context.Clientes.Any(c => c.Id == PedidoCliente.ClienteId);
            if (!clienteExists)
            {
                throw new Exception("ClienteId inválido. O cliente não existe.");
            }

           await _context.Pedidos.AddAsync(PedidoCliente);
        }

        public Task DeleteAsync(PedidoModel PedidoCliente)
        {
            _context.Pedidos.Remove(PedidoCliente);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(PedidoModel PedidoCliente)
        {
            _context.Pedidos.Update(PedidoCliente);
            return Task.CompletedTask;
        }

        public async Task<bool> SaveAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        

    }
}
