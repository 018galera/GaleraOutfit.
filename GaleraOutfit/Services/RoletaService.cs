using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Services
{
    public class RoletaService
    {
        private readonly ApplicationDbContext _context;
        private readonly PontosService _pontosService;
        private readonly Random _random;

        public RoletaService(ApplicationDbContext context, PontosService pontosService)
        {
            _context = context;
            _pontosService = pontosService;
            _random = new Random();
        }

        public async Task<(bool sucesso, string mensagem, string[] simbolos, bool ganhou)> GirarAsync(string usuarioId)
        {
            var ultimoGiro = await _context.GirosRoleta
                .Where(g => g.UsuarioId == usuarioId)
                .OrderByDescending(g => g.DataGiro)
                .FirstOrDefaultAsync();

            if (ultimoGiro != null && ultimoGiro.DataGiro.Date == DateTime.Now.Date)
            {
                return (false, "Você já girou hoje. Tente novamente amanhã.", Array.Empty<string>(), false);
            }

            bool ganhou = _random.Next(0, 2) == 1; // 50/50

            string premio;
            string[] simbolos;

            if (ganhou)
            {
                var premios = new List<(string Premio, string Simbolo)>
                {
                    ("Vale Presente", "🎁"),
                    ("Cupom de Desconto", "🏷️"),
                    ("Boné", "🧢"),
                    ("Moletom", "🧥"),
                    ("50 Pontos Extras", "⭐")
                };

                var escolhido = premios[_random.Next(premios.Count)];

                premio = escolhido.Premio;
                simbolos = new[] { escolhido.Simbolo, escolhido.Simbolo, escolhido.Simbolo };

                if (premio == "50 Pontos Extras")
                {
                    await _pontosService.AdicionarPontosAsync(usuarioId, 50, "Roleta premiada");
                }
            }
            else
            {
                var simbolosPerda = new List<string> { "❌", "💀", "🪫", "🔒", "🌑", "⚠️" };

                string s1 = simbolosPerda[_random.Next(simbolosPerda.Count)];
                string s2 = simbolosPerda[_random.Next(simbolosPerda.Count)];
                string s3 = simbolosPerda[_random.Next(simbolosPerda.Count)];

                while (s1 == s2 && s2 == s3)
                {
                    s3 = simbolosPerda[_random.Next(simbolosPerda.Count)];
                }

                premio = "Não foi dessa vez";
                simbolos = new[] { s1, s2, s3 };
            }

            var giro = new GiroRoleta
            {
                UsuarioId = usuarioId,
                Premio = premio,
                Ganhou = ganhou,
                DataGiro = DateTime.Now
            };

            _context.GirosRoleta.Add(giro);
            await _context.SaveChangesAsync();

            return (true, premio, simbolos, ganhou);
        }
    }
}