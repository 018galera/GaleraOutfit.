using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCupomController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminCupomController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ======================= LISTAR CUPONS =======================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var cupons = await _context.CuponsDesconto
                    .OrderByDescending(c => c.DataCriacao)
                    .ToListAsync();
                return View(cupons);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar cupons: {ex.Message}";
                return View(new List<CupomDesconto>());
            }
        }

        // ======================= CRIAR CUPOM =======================
        [HttpGet]
        public IActionResult Criar()
        {
            return View(new CupomDesconto
            {
                DataInicio = DateTime.Now,
                DataExpiracao = DateTime.Now.AddMonths(1),
                Ativo = true,
                TipoDesconto = "Porcentagem",
                ValorDesconto = 10,
                QuantidadeDisponivel = 100,
                UsosPorUsuario = 1
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(CupomDesconto model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                // Verificar se código já existe
                var existe = await _context.CuponsDesconto.AnyAsync(c => c.Codigo == model.Codigo);
                if (existe)
                {
                    ModelState.AddModelError("Codigo", "Já existe um cupom com este código.");
                    return View(model);
                }

                model.Codigo = model.Codigo.ToUpper().Trim();
                model.DataCriacao = DateTime.Now;

                _context.CuponsDesconto.Add(model);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Cupom criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao criar cupom: {ex.Message}";
                return View(model);
            }
        }

        // ======================= EDITAR CUPOM =======================
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var cupom = await _context.CuponsDesconto.FindAsync(id);
                if (cupom == null)
                    return NotFound();

                return View(cupom);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar cupom: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(CupomDesconto model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var cupom = await _context.CuponsDesconto.FindAsync(model.Id);
                if (cupom == null)
                    return NotFound();

                // Verificar duplicidade de código
                var existe = await _context.CuponsDesconto
                    .AnyAsync(c => c.Codigo == model.Codigo && c.Id != model.Id);
                if (existe)
                {
                    ModelState.AddModelError("Codigo", "Já existe um cupom com este código.");
                    return View(model);
                }

                cupom.Codigo = model.Codigo.ToUpper().Trim();
                cupom.TipoDesconto = model.TipoDesconto;
                cupom.ValorDesconto = model.ValorDesconto;
                cupom.ValorMinimo = model.ValorMinimo;
                cupom.DataInicio = model.DataInicio;
                cupom.DataExpiracao = model.DataExpiracao;
                cupom.QuantidadeDisponivel = model.QuantidadeDisponivel;
                cupom.UsosPorUsuario = model.UsosPorUsuario;
                cupom.Ativo = model.Ativo;
                cupom.Descricao = model.Descricao;

                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Cupom atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar cupom: {ex.Message}";
                return View(model);
            }
        }

        // ======================= EXCLUIR CUPOM =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                var cupom = await _context.CuponsDesconto.FindAsync(id);
                if (cupom == null)
                    return NotFound();

                // Verificar se já foi usado
                var usos = await _context.CuponsUso.AnyAsync(u => u.CupomId == id);
                if (usos)
                {
                    TempData["Erro"] = "Não é possível excluir este cupom pois já foi utilizado.";
                    return RedirectToAction(nameof(Index));
                }

                _context.CuponsDesconto.Remove(cupom);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Cupom excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao excluir cupom: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // ======================= DETALHES DO CUPOM =======================
        [HttpGet]
        public async Task<IActionResult> Detalhes(int id)
        {
            try
            {
                var cupom = await _context.CuponsDesconto
                    .Include(c => c.Usos)
                    .ThenInclude(u => u.Usuario)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (cupom == null)
                    return NotFound();

                return View(cupom);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar detalhes: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}