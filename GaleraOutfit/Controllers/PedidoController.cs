using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize]
    public class PedidoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PedidoController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> MeusPedidos()
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    TempData["Erro"] = "Faça login para continuar.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                var pedidos = await _context.Pedidos
                    .Where(p => p.UsuarioId == usuario.Id)
                    .OrderByDescending(p => p.DataPedido)
                    .ToListAsync();

                ViewBag.Pedidos = pedidos;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar pedidos: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Detalhe(int id)
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    TempData["Erro"] = "Faça login para continuar.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                // Busca o pedido com todos os relacionamentos
                var pedido = await _context.Pedidos
                    .Include(p => p.Itens)
                        .ThenInclude(i => i.Produto)
                    .Include(p => p.Itens)
                        .ThenInclude(i => i.ProdutoVariacao)
                    .FirstOrDefaultAsync(p => p.Id == id && p.UsuarioId == usuario.Id);

                if (pedido == null)
                {
                    TempData["Erro"] = "Pedido não encontrado.";
                    return RedirectToAction(nameof(MeusPedidos));
                }

                return View(pedido);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar detalhe do pedido: {ex.Message}";
                return RedirectToAction(nameof(MeusPedidos));
            }
        }
    }
}