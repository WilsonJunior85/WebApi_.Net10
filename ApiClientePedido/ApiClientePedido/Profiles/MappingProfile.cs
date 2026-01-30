using ApiClientePedido.Dtos;
using ApiClientePedido.Models;
using AutoMapper;

namespace ApiClientePedido.Profiles
{
    public class MappingProfile: Profile
    {

        public MappingProfile()
        {
            // Cliente
            CreateMap<ClienteModel, ClienteReadDto>().ReverseMap();
            CreateMap<ClienteModel, ClienteCreateEditDto>().ReverseMap();

            //Pedido
            CreateMap<PedidoModel, PedidoReadDto>()
                .ForMember(dest => dest.NomeCliente, opt => opt.MapFrom(ped => ped.Cliente.Nome)).ReverseMap();

            CreateMap<PedidoModel, PedidoCreateEditDto>().ReverseMap();
        }
    }
}
