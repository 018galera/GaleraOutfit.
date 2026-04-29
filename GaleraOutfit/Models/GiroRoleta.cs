namespace GaleraOutfit.Models
{
    public class GiroRoleta
    {
        public int Id { get; set; }

        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        public string Premio { get; set; } = string.Empty;
        public bool Ganhou { get; set; }

        public DateTime DataGiro { get; set; } = DateTime.Now;
    }
}