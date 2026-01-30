using ApiClientePedido.Models;

namespace ApiClientePedido.Repositories
{
    public interface IClienteRepository
    {

        Task<IEnumerable<ClienteModel>> GetAllAsync();
        Task<ClienteModel?> GetByIdAsync(int id);
        //Task<ClienteModel> CreateAsync(ClienteModel cliente);
        Task AddAsync(ClienteModel cliente);
        Task UpdateAsync(ClienteModel cliente);
        Task DeleteAsync(ClienteModel cliente);
        Task<bool> SaveAsync();

    }
}
