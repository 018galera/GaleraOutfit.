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

        public async Task<IActionResult> Index()
        {
            var lista = await _context.Recompensas.ToListAsync();
            return View(lista);
        }

        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(Recompensa model, IFormFile imagem)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (imagem != null)
            {
                var caminho = "/images/recompensas/" + imagem.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + caminho);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await imagem.CopyToAsync(stream);
                }

                model.ImagemUrl = caminho;
            }

            _context.Recompensas.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int id)
        {
            var item = await _context.Recompensas.FindAsync(id);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Recompensa model, IFormFile imagem)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (imagem != null)
            {
                var caminho = "/images/recompensas/" + imagem.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + caminho);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await imagem.CopyToAsync(stream);
                }

                model.ImagemUrl = caminho;
            }

            _context.Recompensas.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Excluir(int id)
        {
            var item = await _context.Recompensas.FindAsync(id);

            if (item != null)
            {
                _context.Recompensas.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}