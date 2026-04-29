namespace GaleraOutfit.Models
{
    public class Recompensa
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;

        public int PontosNecessarios { get; set; }

        public string ImagemUrl { get; set; } = string.Empty;

        public bool Ativo { get; set; } = true;
    }
}