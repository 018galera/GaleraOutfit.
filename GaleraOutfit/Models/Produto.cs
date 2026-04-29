namespace GaleraOutfit.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string DescricaoCurta { get; set; } = string.Empty;
        public string DescricaoCompleta { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public decimal? PrecoPromocional { get; set; }
        public bool Destaque { get; set; }
        public bool Oferta { get; set; }
        public bool Ativo { get; set; }
        public string Genero { get; set; } = string.Empty;

        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        public List<ProdutoVariacao> Variacoes { get; set; } = new();
        public List<ProdutoImagem> Imagens { get; set; } = new();
    }
}