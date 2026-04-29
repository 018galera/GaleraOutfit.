using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize]
    public class CarrinhoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CarrinhoController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    TempData["Erro"] = "Faça login para acessar o carrinho.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                var itens = await _context.CarrinhoItens
                    .Include(c => c.Produto)
                        .ThenInclude(p => p!.Imagens)
                    .Include(c => c.ProdutoVariacao)
                    .Where(c => c.UsuarioId == usuario.Id)
                    .OrderByDescending(c => c.Id)
                    .ToListAsync();

                ViewBag.Itens = itens;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar carrinho: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Adicionar(int produtoId, int produtoVariacaoId, int quantidade)
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    TempData["Erro"] = "Faça login para comprar.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                var produto = await _context.Produtos
                    .FirstOrDefaultAsync(p => p.Id == produtoId && p.Ativo);

                if (produto == null)
                {
                    TempData["Erro"] = "Produto não encontrado.";
                    return RedirectToAction("Catalogo", "Produto");
                }

                var variacao = await _context.ProdutoVariacoes
                    .FirstOrDefaultAsync(v => v.Id == produtoVariacaoId && v.ProdutoId == produtoId);

                if (variacao == null)
                {
                    TempData["Erro"] = "Selecione uma variação válida.";
                    return RedirectToAction("Detalhe", "Produto", new { id = produtoId });
                }

                if (quantidade <= 0)
                {
                    TempData["Erro"] = "Quantidade inválida.";
                    return RedirectToAction("Detalhe", "Produto", new { id = produtoId });
                }

                if (variacao.Estoque < quantidade)
                {
                    TempData["Erro"] = "Estoque insuficiente para essa variação.";
                    return RedirectToAction("Detalhe", "Produto", new { id = produtoId });
                }

                var itemExistente = await _context.CarrinhoItens
                    .FirstOrDefaultAsync(c => c.UsuarioId == usuario.Id && c.ProdutoId == produtoId && c.ProdutoVariacaoId == produtoVariacaoId);

                if (itemExistente != null)
                {
                    var novaQuantidade = itemExistente.Quantidade + quantidade;
                    if (novaQuantidade > variacao.Estoque)
                    {
                        TempData["Erro"] = "A quantidade total no carrinho ultrapassa o estoque disponível.";
                        return RedirectToAction("Detalhe", "Produto", new { id = produtoId });
                    }
                    itemExistente.Quantidade = novaQuantidade;
                }
                else
                {
                    var novoItem = new CarrinhoItem
                    {
                        UsuarioId = usuario.Id,
                        ProdutoId = produtoId,
                        ProdutoVariacaoId = produtoVariacaoId,
                        Quantidade = quantidade,
                        DataAdicao = DateTime.Now
                    };
                    _context.CarrinhoItens.Add(novoItem);
                }

                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Produto adicionado ao carrinho com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao adicionar produto: {ex.Message}";
                return RedirectToAction("Catalogo", "Produto");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Atualizar(int id, int quantidade)
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    TempData["Erro"] = "Faça login para continuar.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                var item = await _context.CarrinhoItens
                    .Include(c => c.ProdutoVariacao)
                    .FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuario.Id);

                if (item == null)
                {
                    TempData["Erro"] = "Item não encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                if (quantidade <= 0)
                {
                    _context.CarrinhoItens.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["Sucesso"] = "Item removido do carrinho.";
                    return RedirectToAction(nameof(Index));
                }

                if (item.ProdutoVariacao == null || quantidade > item.ProdutoVariacao.Estoque)
                {
                    TempData["Erro"] = "Quantidade maior que o estoque disponível.";
                    return RedirectToAction(nameof(Index));
                }

                item.Quantidade = quantidade;
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Carrinho atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar carrinho: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remover(int id)
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    TempData["Erro"] = "Faça login para continuar.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                var item = await _context.CarrinhoItens
                    .FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuario.Id);

                if (item == null)
                {
                    TempData["Erro"] = "Item não encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                _context.CarrinhoItens.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Item removido do carrinho com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao remover item: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}