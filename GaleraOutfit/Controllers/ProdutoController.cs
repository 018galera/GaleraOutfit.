using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    public class ProdutoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProdutoController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Catalogo(string? categoria, string? busca, bool somenteOfertas = false)
        {
            try
            {
                var query = _context.Produtos
                    .Include(p => p.Categoria)
                    .Include(p => p.Imagens)
                    .Include(p => p.Variacoes)
                    .Where(p => p.Ativo)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(categoria))
                {
                    query = query.Where(p => p.Categoria != null && p.Categoria.Nome == categoria);
                }

                if (!string.IsNullOrWhiteSpace(busca))
                {
                    busca = busca.Trim();
                    query = query.Where(p =>
                        p.Nome.Contains(busca) ||
                        p.DescricaoCurta.Contains(busca) ||
                        p.DescricaoCompleta.Contains(busca));
                }

                if (somenteOfertas)
                {
                    query = query.Where(p => p.Oferta || p.PrecoPromocional.HasValue);
                }

                var produtos = await query
                    .OrderByDescending(p => p.Destaque)
                    .ThenByDescending(p => p.Id)
                    .ToListAsync();

                var categorias = await _context.Categorias
                    .OrderBy(c => c.Nome)
                    .Select(c => c.Nome)
                    .ToListAsync();

                ViewBag.Categorias = categorias;
                ViewBag.CategoriaAtual = categoria;
                ViewBag.BuscaAtual = busca;
                ViewBag.SomenteOfertas = somenteOfertas;

                return View(produtos);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar catálogo: {ex.Message}";
                return View(new List<Produto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Detalhe(int id)
        {
            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Categoria)
                    .Include(p => p.Imagens)
                    .Include(p => p.Variacoes)
                    .FirstOrDefaultAsync(p => p.Id == id && p.Ativo);

                if (produto == null)
                {
                    TempData["Erro"] = "Produto não encontrado.";
                    return RedirectToAction(nameof(Catalogo));
                }

                return View(produto);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar produto: {ex.Message}";
                return RedirectToAction(nameof(Catalogo));
            }
        }
    }
}