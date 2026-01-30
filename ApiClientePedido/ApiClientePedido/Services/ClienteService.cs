using ApiClientePedido.Models;
using ApiClientePedido.Repositories;

namespace ApiClientePedido.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repo;

        public ClienteService(IClienteRepository repo)
        {
            _repo = repo;
        }


        public async Task<IEnumerable<ClienteModel>> GetAll()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<ClienteModel?> GetById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<ClienteModel> Create(ClienteModel cliente)
        {
            await _repo.AddAsync(cliente);
            await _repo.SaveAsync();
            return cliente;
        }

        public async Task<bool> Delete(int id)
        {
            var cliente =  await _repo.GetByIdAsync(id);
            if (cliente == null)
                return false;

           await _repo.DeleteAsync(cliente);
           return await _repo.SaveAsync();
        }
      

        public async Task<bool> Update(ClienteModel cliente)
        {
            await _repo.UpdateAsync(cliente);
            return await _repo.SaveAsync();
        }
    }
}
