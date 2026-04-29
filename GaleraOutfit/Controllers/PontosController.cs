using GaleraOutfit.Data;
using GaleraOutfit.Models;
using GaleraOutfit.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize]
    public class PontosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly PontosService _pontosService;

        public PontosController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            PontosService pontosService)
        {
            _context = context;
            _userManager = userManager;
            _pontosService = pontosService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    TempData["Erro"] = "Faça login para continuar.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                var historico = await _context.PontosHistoricos
                    .Where(p => p.UsuarioId == usuario.Id)
                    .OrderByDescending(p => p.Data)
                    .ToListAsync();

                var recompensas = await _context.Recompensas
                    .Where(r => r.Ativo)
                    .OrderBy(r => r.PontosNecessarios)
                    .ToListAsync();

                ViewBag.SaldoAtual = usuario.Pontos;
                ViewBag.UltimoLoginBonus = usuario.UltimoLoginBonus;
                ViewBag.Recompensas = recompensas;

                return View(historico);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar pontos: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginDiario()
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    TempData["Erro"] = "Faça login para continuar.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                if (usuario.UltimoLoginBonus.HasValue)
                {
                    var proximoHorario = usuario.UltimoLoginBonus.Value.AddHours(24);

                    if (DateTime.Now < proximoHorario)
                    {
                        TempData["Erro"] = $"Você já resgatou seu login diário. Tente novamente após {proximoHorario:dd/MM/yyyy HH:mm}.";
                        return RedirectToAction(nameof(Index));
                    }
                }

                usuario.UltimoLoginBonus = DateTime.Now;
                await _userManager.UpdateAsync(usuario);

                await _pontosService.AdicionarPontosAsync(usuario.Id, 10, "Login diário");

                TempData["Sucesso"] = "Você ganhou 10 pontos pelo login diário!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao processar login diário: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> ResgatarRecompensa([FromBody] ResgateRecompensaRequest request)
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    return Json(new { sucesso = false, mensagem = "Usuário não encontrado. Faça login novamente." });
                }

                if (request == null || string.IsNullOrWhiteSpace(request.Nome))
                {
                    return Json(new { sucesso = false, mensagem = "Dados inválidos." });
                }

                if (usuario.Pontos < request.Pontos)
                {
                    return Json(new { sucesso = false, mensagem = $"Pontos insuficientes! Você precisa de {request.Pontos} pontos." });
                }

                // Debita os pontos
                usuario.Pontos -= request.Pontos;
                await _userManager.UpdateAsync(usuario);

                // Registra no histórico
                var historico = new PontoHistorico
                {
                    UsuarioId = usuario.Id,
                    Pontos = request.Pontos,
                    Tipo = "Débito",
                    Origem = $"Resgate: {request.Nome}",
                    Data = DateTime.Now
                };

                _context.PontosHistoricos.Add(historico);
                await _context.SaveChangesAsync();

                return Json(new { sucesso = true, mensagem = $"✅ {request.Nome} resgatado com sucesso! Pontos debitados: {request.Pontos}" });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = $"Erro ao resgatar: {ex.Message}" });
            }
        }

        // Classe auxiliar para receber os dados do resgate
        public class ResgateRecompensaRequest
        {
            public string Nome { get; set; } = string.Empty;
            public int Pontos { get; set; }
        }
    }
}