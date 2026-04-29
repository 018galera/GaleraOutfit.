namespace GaleraOutfit.Models
{
    public class ResgateRecompensa
    {
        public int Id { get; set; }

        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        public int RecompensaId { get; set; }
        public Recompensa? Recompensa { get; set; }

        public int PontosUtilizados { get; set; }

        public DateTime DataResgate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pendente";
    }
}