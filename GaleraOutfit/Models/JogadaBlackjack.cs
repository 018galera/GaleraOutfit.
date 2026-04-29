using System.ComponentModel.DataAnnotations;

namespace GaleraOutfit.Models
{
    public class JogadaBlackjack
    {
        public int Id { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }
        public DateTime DataJogada { get; set; } = DateTime.Now;
        public int Aposta { get; set; }
        public bool Ganhou { get; set; }
        public int PontosGanhos { get; set; }
    }
}