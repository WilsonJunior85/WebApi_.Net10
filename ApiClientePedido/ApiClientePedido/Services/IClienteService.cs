using ApiClientePedido.Models;

namespace ApiClientePedido.Services
{
    public interface IClienteService
    {
        Task<IEnumerable<ClienteModel>> GetAll();
        Task<ClienteModel?> GetById(int id);
        Task<ClienteModel> Create(ClienteModel cliente);
        Task<bool> Update(ClienteModel cliente);
        Task<bool> Delete(int id);

    }
}
