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
    public class RoletaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoletaService _roletaService;

        public RoletaController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoletaService roletaService)
        {
            _context = context;
            _userManager = userManager;
            _roletaService = roletaService;
        }

        [HttpGet]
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

                var historico = await _context.GirosRoleta
                    .Where(g => g.UsuarioId == usuario.Id)
                    .OrderByDescending(g => g.DataGiro)
                    .ToListAsync();

                ViewBag.Pontos = usuario.Pontos;
                ViewBag.Historico = historico;
                ViewBag.PremiosDisponiveis = ObterPremiosDisponiveis();

                return View();
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar roleta: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<JsonResult> GirarAjax()
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    return Json(new
                    {
                        sucesso = false,
                        mensagem = "Faça login para continuar.",
                        simbolos = new string[] { },
                        ganhou = false,
                        pontos = 0
                    });
                }

                var resultado = await _roletaService.GirarAsync(usuario.Id);
                var usuarioAtualizado = await _userManager.GetUserAsync(User);

                return Json(new
                {
                    sucesso = resultado.sucesso,
                    mensagem = resultado.mensagem,
                    simbolos = resultado.simbolos,
                    ganhou = resultado.ganhou,
                    pontos = usuarioAtualizado?.Pontos ?? 0
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    sucesso = false,
                    mensagem = "Erro interno ao girar a roleta: " + ex.Message,
                    simbolos = new string[] { },
                    ganhou = false,
                    pontos = 0
                });
            }
        }

        private List<PremioRoletaViewModel> ObterPremiosDisponiveis()
        {
            return new List<PremioRoletaViewModel>
            {
                new PremioRoletaViewModel { Nome = "Vale Presente R$50", Icone = "🎁", Pontos = 500, Descricao = "Válido para toda loja" },
                new PremioRoletaViewModel { Nome = "Cupom 10% Off", Icone = "🏷️", Pontos = 300, Descricao = "Desconto em toda loja" },
                new PremioRoletaViewModel { Nome = "Cupom 20% Off", Icone = "🎫", Pontos = 800, Descricao = "Desconto máximo" },
                new PremioRoletaViewModel { Nome = "Frete Grátis", Icone = "🚚", Pontos = 400, Descricao = "Para qualquer lugar" },
                new PremioRoletaViewModel { Nome = "Boné Premium", Icone = "🧢", Pontos = 1000, Descricao = "Exclusivo" },
                new PremioRoletaViewModel { Nome = "Camiseta Exclusiva", Icone = "👕", Pontos = 1500, Descricao = "Edição limitada" },
                new PremioRoletaViewModel { Nome = "+50 Pontos", Icone = "⭐", Pontos = 50, Descricao = "Pontos extras" },
                new PremioRoletaViewModel { Nome = "Moletom Premium", Icone = "🧥", Pontos = 2000, Descricao = "Peça exclusiva" }
            };
        }
    }

    // ViewModel para os prêmios - fora do Controller
    public class PremioRoletaViewModel
    {
        public string Nome { get; set; } = string.Empty;
        public string Icone { get; set; } = string.Empty;
        public int Pontos { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }
}