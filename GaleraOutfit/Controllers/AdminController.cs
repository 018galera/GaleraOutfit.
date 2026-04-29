using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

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

        public async Task<IActionResult> Dashboard()
        {
            var totalProdutos = await _context.Produtos.CountAsync();
            var totalPedidos = await _context.Pedidos.CountAsync();
            var totalClientes = await _userManager.GetUsersInRoleAsync("Cliente");
            var faturamentoTotal = await _context.Pedidos.SumAsync(p => (decimal?)p.Total) ?? 0;

            var pedidosRecentes = await _context.Pedidos
                .OrderByDescending(p => p.DataPedido)
                .Take(5)
                .ToListAsync();

            var inicioMeses = DateTime.Now.AddMonths(-5);
            var pedidosUltimosMeses = await _context.Pedidos
                .Where(p => p.DataPedido >= new DateTime(inicioMeses.Year, inicioMeses.Month, 1))
                .ToListAsync();

            var labelsMeses = new List<string>();
            var valoresMeses = new List<decimal>();

            for (int i = 5; i >= 0; i--)
            {
                var data = DateTime.Now.AddMonths(-i);
                labelsMeses.Add(data.ToString("MM/yyyy"));

                var totalMes = pedidosUltimosMeses
                    .Where(p => p.DataPedido.Month == data.Month && p.DataPedido.Year == data.Year)
                    .Sum(p => p.Total);

                valoresMeses.Add(totalMes);
            }

            var produtosMaisVendidos = await _context.PedidoItens
                .Include(pi => pi.Produto)
                .GroupBy(pi => pi.ProdutoId)
                .Select(g => new
                {
                    ProdutoId = g.Key,
                    Nome = g.First().Produto != null ? g.First().Produto!.Nome : "Produto",
                    Quantidade = g.Sum(x => x.Quantidade)
                })
                .OrderByDescending(x => x.Quantidade)
                .Take(5)
                .ToListAsync();

            ViewBag.TotalProdutos = totalProdutos;
            ViewBag.TotalPedidos = totalPedidos;
            ViewBag.TotalClientes = totalClientes.Count;
            ViewBag.FaturamentoTotal = faturamentoTotal;
            ViewBag.PedidosRecentes = pedidosRecentes;

            ViewBag.GraficoMesesLabels = JsonSerializer.Serialize(labelsMeses);
            ViewBag.GraficoMesesValores = JsonSerializer.Serialize(valoresMeses);

            ViewBag.GraficoProdutosLabels = JsonSerializer.Serialize(produtosMaisVendidos.Select(x => x.Nome).ToList());
            ViewBag.GraficoProdutosValores = JsonSerializer.Serialize(produtosMaisVendidos.Select(x => x.Quantidade).ToList());

            return View();
        }
    }
}