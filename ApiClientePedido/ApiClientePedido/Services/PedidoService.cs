using ApiClientePedido.Models;
using ApiClientePedido.Repositories;

namespace ApiClientePedido.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _repo;

        public PedidoService(IPedidoRepository repo)
        {
            _repo = repo;
        }


        public async Task<IEnumerable<PedidoModel>> GetAll()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<PedidoModel?> GetById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<PedidoModel> Create(PedidoModel pedido)
        {
            pedido.DataPedido = DateTime.Now;
            await _repo.AddAsync(pedido);
            await _repo.SaveAsync();

            return pedido;
        }

        public async Task<bool> Delete(int id)
        {
            var pedido = await _repo.GetByIdAsync(id);
            if (pedido == null)
            {
                return false;
            }
            await _repo.DeleteAsync(pedido);
            return await _repo.SaveAsync();
        }

             

        public async Task<bool> Update(PedidoModel pedido)
        {
            await _repo.UpdateAsync(pedido);
            return await _repo.SaveAsync();
        }
    }
}
