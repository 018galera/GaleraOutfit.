using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCategoriaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminCategoriaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ======================= LISTAR CATEGORIAS =======================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var categorias = await _context.Categorias
                    .OrderBy(c => c.Nome)
                    .ToListAsync();
                return View(categorias);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar categorias: {ex.Message}";
                return View(new List<Categoria>());
            }
        }

        // ======================= CRIAR CATEGORIA =======================
        [HttpGet]
        public IActionResult Criar()
        {
            return View(new Categoria());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(Categoria model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var existe = await _context.Categorias.AnyAsync(c => c.Nome == model.Nome);
                if (existe)
                {
                    ModelState.AddModelError("Nome", "Já existe uma categoria com este nome.");
                    return View(model);
                }

                _context.Categorias.Add(model);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Categoria criada com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao criar categoria: {ex.Message}";
                return View(model);
            }
        }

        // ======================= EDITAR CATEGORIA =======================
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var categoria = await _context.Categorias.FindAsync(id);
                if (categoria == null)
                    return NotFound();

                return View(categoria);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar categoria: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Categoria model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var existe = await _context.Categorias
                    .AnyAsync(c => c.Nome == model.Nome && c.Id != model.Id);
                if (existe)
                {
                    ModelState.AddModelError("Nome", "Já existe uma categoria com este nome.");
                    return View(model);
                }

                var categoria = await _context.Categorias.FindAsync(model.Id);
                if (categoria == null)
                    return NotFound();

                categoria.Nome = model.Nome;
                categoria.Descricao = model.Descricao;

                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Categoria atualizada com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar categoria: {ex.Message}";
                return View(model);
            }
        }

        // ======================= EXCLUIR CATEGORIA =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                var categoria = await _context.Categorias.FindAsync(id);
                if (categoria == null)
                    return NotFound();

                // Verificar se existem produtos usando esta categoria
                var produtos = await _context.Produtos.AnyAsync(p => p.CategoriaId == id);
                if (produtos)
                {
                    TempData["Erro"] = "Não é possível excluir esta categoria pois existem produtos associados a ela.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Categorias.Remove(categoria);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Categoria excluída com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao excluir categoria: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}