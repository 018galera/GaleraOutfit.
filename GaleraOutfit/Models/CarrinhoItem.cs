namespace GaleraOutfit.Models
{
    public class CarrinhoItem
    {
        public int Id { get; set; }

        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; }

        public int ProdutoVariacaoId { get; set; }
        public ProdutoVariacao? ProdutoVariacao { get; set; }

        public int Quantidade { get; set; }
        public DateTime DataAdicao { get; set; } = DateTime.Now;
    }
}