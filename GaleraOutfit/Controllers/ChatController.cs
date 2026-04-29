using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize(Roles = "Admin,Funcionario")]
    public class ChatController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public ChatController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index(string? destinoId)
        {
            try
            {
                var usuarioLogado = await _userManager.GetUserAsync(User);

                if (usuarioLogado == null)
                    return RedirectToAction("EscolherLogin", "Auth");

                if (User.IsInRole("Admin"))
                {
                    var funcionarios = await _userManager.GetUsersInRoleAsync("Funcionario");
                    ViewBag.UsuariosChat = funcionarios;
                }
                else if (User.IsInRole("Funcionario"))
                {
                    var admins = await _userManager.GetUsersInRoleAsync("Admin");
                    ViewBag.UsuariosChat = admins;
                }

                ViewBag.UsuarioLogadoId = usuarioLogado.Id;
                ViewBag.UsuarioLogadoNome = usuarioLogado.NomeCompleto;
                ViewBag.DestinoId = destinoId;

                List<ChatMensagem> historico = new();

                if (!string.IsNullOrEmpty(destinoId))
                {
                    historico = await _context.ChatMensagens
                        .Where(m =>
                            (m.RemetenteId == usuarioLogado.Id && m.DestinatarioId == destinoId) ||
                            (m.RemetenteId == destinoId && m.DestinatarioId == usuarioLogado.Id))
                        .OrderBy(m => m.DataEnvio)
                        .ToListAsync();

                    var mensagensNaoLidas = await _context.ChatMensagens
                        .Where(m => m.RemetenteId == destinoId && m.DestinatarioId == usuarioLogado.Id && !m.Lida)
                        .ToListAsync();

                    if (mensagensNaoLidas.Any())
                    {
                        foreach (var msg in mensagensNaoLidas)
                        {
                            msg.Lida = true;
                        }
                        await _context.SaveChangesAsync();
                    }
                }

                return View(historico);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar chat: {ex.Message}";
                return RedirectToAction("Home", "Funcionario");
            }
        }
    }
}