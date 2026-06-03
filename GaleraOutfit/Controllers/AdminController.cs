using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ======================= DASHBOARD PRINCIPAL =======================
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var totalProdutos = await _context.Produtos.CountAsync();
                var totalPedidos = await _context.Pedidos.CountAsync();
                var totalClientes = (await _userManager.GetUsersInRoleAsync("Cliente")).Count;
                var faturamentoTotal = await _context.Pedidos.SumAsync(p => (decimal?)p.Total) ?? 0;

                var pedidosRecentes = await _context.Pedidos
                    .OrderByDescending(p => p.DataPedido)
                    .Take(10)
                    .ToListAsync();

                // Gráfico de vendas mensais
                var mesesLabels = new List<string>();
                var mesesValores = new List<decimal>();
                for (int i = 5; i >= 0; i--)
                {
                    var data = DateTime.Now.AddMonths(-i);
                    mesesLabels.Add(data.ToString("MMM/yyyy"));
                    var total = await _context.Pedidos
                        .Where(p => p.DataPedido.Year == data.Year && p.DataPedido.Month == data.Month)
                        .SumAsync(p => (decimal?)p.Total) ?? 0;
                    mesesValores.Add(total);
                }

                // Produtos mais vendidos
                var produtosMaisVendidos = await _context.PedidoItens
                    .Include(pi => pi.Produto)
                    .GroupBy(pi => pi.ProdutoId)
                    .Select(g => new
                    {
                        Nome = g.First().Produto != null ? g.First().Produto.Nome : "Produto",
                        Quantidade = g.Sum(x => x.Quantidade)
                    })
                    .OrderByDescending(x => x.Quantidade)
                    .Take(5)
                    .ToListAsync();

                // Vendas por categoria
                var vendasPorCategoria = await _context.PedidoItens
                    .Include(pi => pi.Produto)
                    .ThenInclude(p => p!.Categoria)
                    .Where(pi => pi.Produto != null && pi.Produto.Categoria != null)
                    .GroupBy(pi => pi.Produto.Categoria.Nome)
                    .Select(g => new
                    {
                        Categoria = g.Key,
                        Total = g.Sum(x => x.Quantidade * x.PrecoUnitario)
                    })
                    .ToListAsync();

                ViewBag.TotalProdutos = totalProdutos;
                ViewBag.TotalPedidos = totalPedidos;
                ViewBag.TotalClientes = totalClientes;
                ViewBag.FaturamentoTotal = faturamentoTotal;
                ViewBag.PedidosRecentes = pedidosRecentes;
                ViewBag.ProdutosMaisVendidos = produtosMaisVendidos;
                ViewBag.VendasPorCategoria = vendasPorCategoria;
                ViewBag.MesesLabels = System.Text.Json.JsonSerializer.Serialize(mesesLabels);
                ViewBag.MesesValores = System.Text.Json.JsonSerializer.Serialize(mesesValores);

                return View();
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar dashboard: {ex.Message}";
                return View();
            }
        }

        // ======================= DADOS PARA AJAX =======================
        [HttpGet]
        public async Task<JsonResult> DashboardData()
        {
            try
            {
                var totalProdutos = await _context.Produtos.CountAsync();
                var totalPedidos = await _context.Pedidos.CountAsync();
                var totalClientes = (await _userManager.GetUsersInRoleAsync("Cliente")).Count;
                var faturamentoTotal = await _context.Pedidos.SumAsync(p => (decimal?)p.Total) ?? 0;

                var mesesLabels = new List<string>();
                var mesesValores = new List<decimal>();
                for (int i = 5; i >= 0; i--)
                {
                    var data = DateTime.Now.AddMonths(-i);
                    mesesLabels.Add(data.ToString("MMM/yyyy"));
                    var total = await _context.Pedidos
                        .Where(p => p.DataPedido.Year == data.Year && p.DataPedido.Month == data.Month)
                        .SumAsync(p => (decimal?)p.Total) ?? 0;
                    mesesValores.Add(total);
                }

                var produtosMaisVendidos = await _context.PedidoItens
                    .Include(pi => pi.Produto)
                    .GroupBy(pi => pi.ProdutoId)
                    .Select(g => new
                    {
                        nome = g.First().Produto != null ? g.First().Produto.Nome : "Produto",
                        quantidade = g.Sum(x => x.Quantidade)
                    })
                    .OrderByDescending(x => x.quantidade)
                    .Take(5)
                    .ToListAsync();

                var vendasPorCategoria = await _context.PedidoItens
                    .Include(pi => pi.Produto)
                    .ThenInclude(p => p!.Categoria)
                    .Where(pi => pi.Produto != null && pi.Produto.Categoria != null)
                    .GroupBy(pi => pi.Produto.Categoria.Nome)
                    .Select(g => new
                    {
                        categoria = g.Key,
                        total = g.Sum(x => x.Quantidade * x.PrecoUnitario)
                    })
                    .ToListAsync();

                var ultimosPedidos = await _context.Pedidos
                    .OrderByDescending(p => p.DataPedido)
                    .Take(10)
                    .Select(p => new
                    {
                        p.Id,
                        cliente = p.NomeCliente,
                        total = p.Total.ToString("N2"),
                        status = p.Status
                    })
                    .ToListAsync();

                return Json(new
                {
                    totalProdutos,
                    totalPedidos,
                    totalClientes,
                    faturamentoTotal = faturamentoTotal.ToString("F2"),
                    mesesLabels,
                    mesesValores,
                    produtosMaisVendidos,
                    categoriasLabels = vendasPorCategoria.Select(c => c.categoria),
                    categoriasValores = vendasPorCategoria.Select(c => c.total),
                    ultimosPedidos
                });
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        // ======================= ÚLTIMO PEDIDO PARA NOTIFICAÇÃO =======================
        [HttpGet]
        public async Task<JsonResult> UltimoPedidoId()
        {
            try
            {
                var ultimoId = await _context.Pedidos.MaxAsync(p => (int?)p.Id) ?? 0;
                return Json(new { ultimoId });
            }
            catch (Exception)
            {
                return Json(new { ultimoId = 0 });
            }
        }
    }
}