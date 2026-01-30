using ApiClientePedido.Models;

namespace ApiClientePedido.Repositories
{
    public interface IPedidoRepository
    {

        Task<IEnumerable<PedidoModel>> GetAllAsync();
        Task<PedidoModel?> GetByIdAsync(int id);
        //Task<PedidoModel> CreateAsync(PedidoModel PedidoCliente);
        Task AddAsync(PedidoModel PedidoCliente);
        Task UpdateAsync(PedidoModel PedidoCliente);
        Task DeleteAsync(PedidoModel PedidoCliente);
        Task<bool> SaveAsync();
    }
}
