using GaleraOutfit.Data;
using GaleraOutfit.Models;
using GaleraOutfit.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminProdutoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminProdutoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var produtos = await _context.Produtos
                    .Include(p => p.Categoria)
                    .Include(p => p.Imagens)
                    .OrderByDescending(p => p.Id)
                    .ToListAsync();

                return View(produtos);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar produtos: {ex.Message}";
                return View(new List<Produto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Criar()
        {
            try
            {
                var categorias = await _context.Categorias
                    .OrderBy(c => c.Nome)
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
                    .ToListAsync();

                var model = new ProdutoViewModel
                {
                    Categorias = categorias,
                    Ativo = true
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar formulário: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(ProdutoViewModel model)
        {
            var categorias = await _context.Categorias
                .OrderBy(c => c.Nome)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
                .ToListAsync();

            model.Categorias = categorias;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var produto = new Produto
                {
                    Nome = model.Nome,
                    DescricaoCurta = model.DescricaoCurta,
                    DescricaoCompleta = model.DescricaoCompleta,
                    Preco = model.Preco,
                    PrecoPromocional = model.PrecoPromocional,
                    Destaque = model.Destaque,
                    Oferta = model.Oferta,
                    Ativo = model.Ativo,
                    Genero = model.Genero,
                    CategoriaId = model.CategoriaId
                };

                _context.Produtos.Add(produto);
                await _context.SaveChangesAsync();

                if (model.ImagemArquivo != null && model.ImagemArquivo.Length > 0)
                {
                    var pastaUpload = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "produtos");
                    if (!Directory.Exists(pastaUpload))
                        Directory.CreateDirectory(pastaUpload);

                    var nomeArquivo = $"{produto.Id}_{Guid.NewGuid()}{Path.GetExtension(model.ImagemArquivo.FileName)}";
                    var caminhoArquivo = Path.Combine(pastaUpload, nomeArquivo);

                    using (var stream = new FileStream(caminhoArquivo, FileMode.Create))
                    {
                        await model.ImagemArquivo.CopyToAsync(stream);
                    }

                    var imagem = new ProdutoImagem
                    {
                        ProdutoId = produto.Id,
                        Url = $"/images/produtos/{nomeArquivo}"
                    };

                    _context.ProdutoImagens.Add(imagem);
                    await _context.SaveChangesAsync();
                }

                TempData["Sucesso"] = "Produto cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao cadastrar produto: {ex.Message}";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Imagens)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (produto == null)
                    return NotFound();

                var categorias = await _context.Categorias
                    .OrderBy(c => c.Nome)
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
                    .ToListAsync();

                var model = new ProdutoViewModel
                {
                    Id = produto.Id,
                    Nome = produto.Nome,
                    DescricaoCurta = produto.DescricaoCurta,
                    DescricaoCompleta = produto.DescricaoCompleta,
                    Preco = produto.Preco,
                    PrecoPromocional = produto.PrecoPromocional,
                    Destaque = produto.Destaque,
                    Oferta = produto.Oferta,
                    Ativo = produto.Ativo,
                    Genero = produto.Genero,
                    CategoriaId = produto.CategoriaId,
                    Categorias = categorias,
                    ImagemAtualUrl = produto.Imagens.FirstOrDefault()?.Url
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar produto: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(ProdutoViewModel model)
        {
            var categorias = await _context.Categorias
                .OrderBy(c => c.Nome)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
                .ToListAsync();

            model.Categorias = categorias;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Imagens)
                    .FirstOrDefaultAsync(p => p.Id == model.Id);

                if (produto == null)
                    return NotFound();

                produto.Nome = model.Nome;
                produto.DescricaoCurta = model.DescricaoCurta;
                produto.DescricaoCompleta = model.DescricaoCompleta;
                produto.Preco = model.Preco;
                produto.PrecoPromocional = model.PrecoPromocional;
                produto.Destaque = model.Destaque;
                produto.Oferta = model.Oferta;
                produto.Ativo = model.Ativo;
                produto.Genero = model.Genero;
                produto.CategoriaId = model.CategoriaId;

                if (model.ImagemArquivo != null && model.ImagemArquivo.Length > 0)
                {
                    var pastaUpload = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "produtos");
                    if (!Directory.Exists(pastaUpload))
                        Directory.CreateDirectory(pastaUpload);

                    var nomeArquivo = $"{produto.Id}_{Guid.NewGuid()}{Path.GetExtension(model.ImagemArquivo.FileName)}";
                    var caminhoArquivo = Path.Combine(pastaUpload, nomeArquivo);

                    using (var stream = new FileStream(caminhoArquivo, FileMode.Create))
                    {
                        await model.ImagemArquivo.CopyToAsync(stream);
                    }

                    var imagemAntiga = produto.Imagens.FirstOrDefault();
                    if (imagemAntiga != null)
                    {
                        _context.ProdutoImagens.Remove(imagemAntiga);
                    }

                    var novaImagem = new ProdutoImagem
                    {
                        ProdutoId = produto.Id,
                        Url = $"/images/produtos/{nomeArquivo}"
                    };

                    _context.ProdutoImagens.Add(novaImagem);
                }

                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Produto atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar produto: {ex.Message}";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Remover(int id)
        {
            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Imagens)
                    .Include(p => p.Categoria)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (produto == null)
                    return NotFound();

                return View(produto);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar produto: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverConfirmado(int id)
        {
            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Imagens)
                    .Include(p => p.Variacoes)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (produto == null)
                    return NotFound();

                // Remover imagens
                foreach (var imagem in produto.Imagens)
                {
                    _context.ProdutoImagens.Remove(imagem);
                }

                // Remover variações
                foreach (var variacao in produto.Variacoes)
                {
                    _context.ProdutoVariacoes.Remove(variacao);
                }

                // Remover produto
                _context.Produtos.Remove(produto);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Produto excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao excluir produto: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Variacoes(int id)
        {
            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Variacoes)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (produto == null)
                    return NotFound();

                return View(produto);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar variações: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarVariacao(int produtoId, string cor, string tamanho, int estoque, string sku)
        {
            try
            {
                var variacao = new ProdutoVariacao
                {
                    ProdutoId = produtoId,
                    Cor = cor,
                    Tamanho = tamanho,
                    Estoque = estoque,
                    SKU = sku
                };

                _context.ProdutoVariacoes.Add(variacao);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Variação adicionada com sucesso!";
                return RedirectToAction(nameof(Variacoes), new { id = produtoId });
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao adicionar variação: {ex.Message}";
                return RedirectToAction(nameof(Variacoes), new { id = produtoId });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverVariacao(int id)
        {
            try
            {
                var variacao = await _context.ProdutoVariacoes.FindAsync(id);
                if (variacao != null)
                {
                    var produtoId = variacao.ProdutoId;
                    _context.ProdutoVariacoes.Remove(variacao);
                    await _context.SaveChangesAsync();
                    TempData["Sucesso"] = "Variação removida com sucesso!";
                    return RedirectToAction(nameof(Variacoes), new { id = produtoId });
                }

                TempData["Erro"] = "Variação não encontrada.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao remover variação: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}