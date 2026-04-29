namespace GaleraOutfit.Models
{
    public class ProdutoImagem
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;

        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; }
    }
}