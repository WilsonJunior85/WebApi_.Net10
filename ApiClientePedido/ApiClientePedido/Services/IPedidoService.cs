using ApiClientePedido.Models;

namespace ApiClientePedido.Services
{
    public interface IPedidoService
    {
        Task<IEnumerable<PedidoModel>> GetAll();
        Task<PedidoModel?> GetById(int id);
        Task<PedidoModel> Create(PedidoModel pedido);
        Task<bool> Update(PedidoModel pedido);
        Task<bool> Delete(int id);
    }
}
