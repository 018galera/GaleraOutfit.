using GaleraOutfit.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminPedidoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminPedidoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pedidos = await _context.Pedidos
                .OrderByDescending(p => p.DataPedido)
                .ToListAsync();

            return View(pedidos);
        }

        public async Task<IActionResult> Detalhe(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.ProdutoVariacao)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            return View(pedido);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AtualizarStatus(int id, string status)
        {
            var pedido = await _context.Pedidos.FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            pedido.Status = status;
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Status do pedido atualizado com sucesso.";
            return RedirectToAction(nameof(Detalhe), new { id });
        }
    }
}