namespace GaleraOutfit.Models
{
    public class ProdutoVariacao
    {
        public int Id { get; set; }

        public int ProdutoId { get; set; }
        public Produto Produto { get; set; } = null!;

        public string Cor { get; set; } = string.Empty;
        public string Tamanho { get; set; } = string.Empty;

        public int Estoque { get; set; }

        public string? SKU { get; set; }
    }
}