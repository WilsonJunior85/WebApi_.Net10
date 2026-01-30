namespace ApiClientePedido.Models
{
    public class ClienteModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }



        public ICollection<PedidoModel> Pedidos{ get; set; }

    }
}
