namespace GaleraOutfit.Models
{
    public class IdeiaUsuario
    {
        public int Id { get; set; }

        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string CategoriaSugerida { get; set; } = string.Empty;
        public string CorDesejada { get; set; } = string.Empty;
        public decimal? FaixaPreco { get; set; }
        public string? ImagemReferenciaUrl { get; set; }
        public string? Observacoes { get; set; }
        public string Status { get; set; } = "Em análise";
        public DateTime DataCriacao { get; set; } = DateTime.Now;
    }
}