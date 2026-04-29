using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Services
{
    public class PontosService
    {
        private readonly ApplicationDbContext _context;

        public PontosService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarPontosAsync(string usuarioId, int pontos, string origem, string tipo = "Crédito")
        {
            var usuario = await _context.Users.FirstOrDefaultAsync(u => u.Id == usuarioId);

            if (usuario == null)
                return;

            usuario.Pontos += pontos;

            var historico = new PontoHistorico
            {
                UsuarioId = usuarioId,
                Pontos = pontos,
                Origem = origem,
                Tipo = tipo,
                Data = DateTime.Now
            };

            _context.PontosHistoricos.Add(historico);
            await _context.SaveChangesAsync();
        }
    }
}