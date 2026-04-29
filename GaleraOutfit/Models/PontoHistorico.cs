namespace GaleraOutfit.Models
{
    public class PontoHistorico
    {
        public int Id { get; set; }

        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        public int Pontos { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Origem { get; set; } = string.Empty;
        public DateTime Data { get; set; } = DateTime.Now;
    }
}