using Microsoft.AspNetCore.Identity;

namespace GaleraOutfit.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string NomeCompleto { get; set; } = string.Empty;
        public int Pontos { get; set; } = 0;
        public DateTime? UltimoLoginBonus { get; set; }
        public bool EhFuncionario { get; set; } = false;
        public decimal MetaMensal { get; set; } = 0;
        public decimal VendasMes { get; set; } = 0;
    }
}