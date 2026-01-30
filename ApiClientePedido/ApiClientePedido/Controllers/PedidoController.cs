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
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;
        private readonly IMapper _mapper;
        private readonly IClienteService _clienteService;

        public PedidoController(IPedidoService pedidoService, IMapper mapper, IClienteService clienteService)
        {
            _pedidoService = pedidoService;
            _mapper = mapper;
            _clienteService = clienteService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<PedidoReadDto>>> GetAll()
        {
            var pedidos = await _pedidoService.GetAll();
            return Ok(_mapper.Map<IEnumerable<PedidoReadDto>>(pedidos));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<PedidoReadDto>>> GetById(int id)
        {
            var pedido = await _pedidoService.GetById(id);
            if (pedido == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<PedidoReadDto>(pedido));
        }

        [HttpPost]
        public async Task<ActionResult<PedidoReadDto>> Create(PedidoCreateEditDto pedidoCreateEditDto)
        {
            var cliente = await _clienteService.GetById(pedidoCreateEditDto.ClienteId);
            if (cliente == null)
            {
                return NotFound("ClienteId inválido.");
            }
            var pedidoModel = _mapper.Map<PedidoModel>(pedidoCreateEditDto);
            var createdPedido = await _pedidoService.Create(pedidoModel);
            var pedidoReadDto = _mapper.Map<PedidoReadDto>(createdPedido);

            return CreatedAtAction(nameof(GetById), new { id = pedidoReadDto.Id }, pedidoReadDto);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, PedidoCreateEditDto pedidoCreateEditDto)
        {
            var existePedido = await _pedidoService.GetById(id);
            if (existePedido == null)
            {
                return NotFound();
            }
            _mapper.Map(pedidoCreateEditDto, existePedido);
            await _pedidoService.Update(existePedido);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existePedido = await _pedidoService.GetById(id);
            if (existePedido == null)
            {
                return NotFound();
            }
            await _pedidoService.Delete(id);
            return NoContent();
        }



    }
}
