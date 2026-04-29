using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize]
    public class RecompensaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RecompensaController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                TempData["Erro"] = "Faça login para continuar.";
                return RedirectToAction("EscolherLogin", "Auth");
            }

            var recompensas = await _context.Recompensas
                .Where(r => r.Ativo)
                .OrderBy(r => r.PontosNecessarios)
                .ToListAsync();

            var historico = await _context.ResgatesRecompensas
                .Include(r => r.Recompensa)
                .Where(r => r.UsuarioId == usuario.Id)
                .OrderByDescending(r => r.DataResgate)
                .Take(8)
                .ToListAsync();

            ViewBag.PontosUsuario = usuario.Pontos;
            ViewBag.Historico = historico;

            return View(recompensas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resgatar(int recompensaId)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                TempData["Erro"] = "Faça login para continuar.";
                return RedirectToAction("EscolherLogin", "Auth");
            }

            var recompensa = await _context.Recompensas
                .FirstOrDefaultAsync(r => r.Id == recompensaId && r.Ativo);

            if (recompensa == null)
            {
                TempData["Erro"] = "Recompensa não encontrada.";
                return RedirectToAction(nameof(Index));
            }

            if (usuario.Pontos < recompensa.PontosNecessarios)
            {
                TempData["Erro"] = "Você não possui pontos suficientes para esse resgate.";
                return RedirectToAction(nameof(Index));
            }

            usuario.Pontos -= recompensa.PontosNecessarios;

            var resgate = new ResgateRecompensa
            {
                UsuarioId = usuario.Id,
                RecompensaId = recompensa.Id,
                PontosUtilizados = recompensa.PontosNecessarios,
                DataResgate = DateTime.Now,
                Status = "Pendente"
            };

            _context.ResgatesRecompensas.Add(resgate);

            var historicoPontos = new PontoHistorico
            {
                UsuarioId = usuario.Id,
                Pontos = recompensa.PontosNecessarios,
                Tipo = "Débito",
                Origem = $"Resgate: {recompensa.Nome}",
                Data = DateTime.Now
            };

            _context.PontosHistoricos.Add(historicoPontos);

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Resgate realizado com sucesso: {recompensa.Nome}.";
            return RedirectToAction(nameof(Index));
        }
    }
}