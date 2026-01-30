using ApiClientePedido.Dtos;
using ApiClientePedido.Models;
using ApiClientePedido.Services;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiClientePedido.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _clienteService;
        private readonly IMapper _mapper;

        public ClienteController(IClienteService clienteService, IMapper mapper)
        {
            _clienteService = clienteService;
            _mapper = mapper;
        }




        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClienteReadDto>>> Get() 
        { 
            var clientes = await _clienteService.GetAll();
            //return Ok(Clientes);
            return Ok(_mapper.Map<IEnumerable<ClienteReadDto>>(clientes));

        }


        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<ClienteReadDto>>> GetById(int id)
        {
            var cliente = await _clienteService.GetById(id);
            //return Ok(Clientes);
            return Ok(_mapper.Map<ClienteReadDto>(cliente));

        }

        [HttpPost]
        public async Task<ActionResult<ClienteReadDto>> Post(ClienteCreateEditDto clienteCreateEditDto)
        {
            var cliente = _mapper.Map<ClienteModel>(clienteCreateEditDto);
            await _clienteService.Create(cliente);
            var clienteRead = _mapper.Map<ClienteReadDto>(cliente);

            return CreatedAtAction(nameof(GetById), new { id = clienteRead.Id }, clienteRead);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, ClienteCreateEditDto clienteCreateEditDto)
        {
            var clienteExistente = await _clienteService.GetById(id);
            if (clienteExistente == null)
            {
                return NotFound();
            }
            _mapper.Map(clienteCreateEditDto, clienteExistente);
            await _clienteService.Update(clienteExistente);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var clienteExistente = await _clienteService.GetById(id);
            if (clienteExistente == null)
            {
                return NotFound();
            }
            await _clienteService.Delete(id);
            return NoContent();
        }


    }
}
