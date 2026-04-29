namespace GaleraOutfit.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        public DateTime DataPedido { get; set; } = DateTime.Now;

        public decimal Total { get; set; }

        public string Status { get; set; } = "Criado";

        public string NomeCliente { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string CEP { get; set; } = string.Empty;

        public string MetodoPagamento { get; set; } = string.Empty;

        public List<PedidoItem> Itens { get; set; } = new();
    }
}