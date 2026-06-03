using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminRecompensaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminRecompensaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var recompensas = await _context.Recompensas.OrderBy(r => r.PontosNecessarios).ToListAsync();
            return View(recompensas);
        }

        [HttpGet]
        public IActionResult Criar()
        {
            return View(new Recompensa { Ativo = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(Recompensa model, IFormFile imagem)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                if (imagem != null && imagem.Length > 0)
                {
                    var pasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "recompensas");
                    if (!Directory.Exists(pasta)) Directory.CreateDirectory(pasta);
                    var nome = $"{Guid.NewGuid()}{Path.GetExtension(imagem.FileName)}";
                    var caminho = Path.Combine(pasta, nome);
                    using var stream = new FileStream(caminho, FileMode.Create);
                    await imagem.CopyToAsync(stream);
                    model.ImagemUrl = $"/images/recompensas/{nome}";
                }

                _context.Recompensas.Add(model);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Recompensa criada com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao criar: {ex.Message}";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var recompensa = await _context.Recompensas.FindAsync(id);
            if (recompensa == null) return NotFound();
            return View(recompensa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Recompensa model, IFormFile imagem)
        {
            try
            {
                var recompensa = await _context.Recompensas.FindAsync(model.Id);
                if (recompensa == null) return NotFound();

                recompensa.Nome = model.Nome;
                recompensa.Descricao = model.Descricao;
                recompensa.PontosNecessarios = model.PontosNecessarios;
                recompensa.Ativo = model.Ativo;

                if (imagem != null && imagem.Length > 0)
                {
                    var pasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "recompensas");
                    if (!Directory.Exists(pasta)) Directory.CreateDirectory(pasta);
                    var nome = $"{Guid.NewGuid()}{Path.GetExtension(imagem.FileName)}";
                    var caminho = Path.Combine(pasta, nome);
                    using var stream = new FileStream(caminho, FileMode.Create);
                    await imagem.CopyToAsync(stream);
                    recompensa.ImagemUrl = $"/images/recompensas/{nome}";
                }

                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Recompensa atualizada com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar: {ex.Message}";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var recompensa = await _context.Recompensas.FindAsync(id);
            if (recompensa != null)
            {
                _context.Recompensas.Remove(recompensa);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Recompensa excluída com sucesso!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<JsonResult> Stats()
        {
            var totalResgates = await _context.ResgatesRecompensas.CountAsync();
            var pontosDistribuidos = await _context.ResgatesRecompensas.SumAsync(r => (int?)r.PontosUtilizados) ?? 0;
            return Json(new { totalResgates, pontosDistribuidos });
        }
    }
}