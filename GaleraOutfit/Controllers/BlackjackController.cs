using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize]
    public class BlackjackController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BlackjackController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("EscolherLogin", "Auth");

            var jogadasHoje = await _context.JogadasBlackjack
                .Where(j => j.UsuarioId == usuario.Id && j.DataJogada.Date == DateTime.Now.Date)
                .CountAsync();

            ViewBag.Pontos = usuario.Pontos;
            ViewBag.JogadasHoje = jogadasHoje;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> RegistrarJogada([FromBody] JogadaBlackjackRequest request)
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);
                if (usuario == null) return Json(new { sucesso = false });

                var jogadasHoje = await _context.JogadasBlackjack
                    .Where(j => j.UsuarioId == usuario.Id && j.DataJogada.Date == DateTime.Now.Date)
                    .CountAsync();

                if (jogadasHoje >= 3) return Json(new { sucesso = false, mensagem = "Limite diário atingido" });

                var jogada = new JogadaBlackjack
                {
                    UsuarioId = usuario.Id,
                    DataJogada = DateTime.Now,
                    Aposta = request.Aposta,
                    Ganhou = request.Ganhou,
                    PontosGanhos = request.PontosGanhos
                };
                _context.JogadasBlackjack.Add(jogada);

                if (request.Ganhou)
                {
                    usuario.Pontos += request.PontosGanhos;
                }
                else if (request.PontosGanhos > 0)
                {
                    usuario.Pontos -= request.Aposta;
                }
                await _userManager.UpdateAsync(usuario);
                await _context.SaveChangesAsync();

                return Json(new { sucesso = true });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = ex.Message });
            }
        }
    }

    public class JogadaBlackjackRequest
    {
        public bool Ganhou { get; set; }
        public int PontosGanhos { get; set; }
        public int Aposta { get; set; }
    }
}