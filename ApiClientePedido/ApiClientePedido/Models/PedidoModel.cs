namespace ApiClientePedido.Models
{
    public class PedidoModel
    {
        public int Id { get; set; }
        public DateTime DataPedido { get; set; }
        public decimal ValorTotal { get; set; }
        public string Status { get; set; }




        public int ClienteId { get; set; }
        public ClienteModel Cliente { get; set; }
    }
}
