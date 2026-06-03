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

        // ======================= LISTAR PRODUTOS =======================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var produtos = await _context.Produtos
                    .Include(p => p.Categoria)
                    .Include(p => p.Imagens)
                    .Include(p => p.Variacoes)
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

        // ======================= CRIAR PRODUTO =======================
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
                    Ativo = true,
                    Variacoes = new List<ProdutoVariacaoViewModel>()
                };

                model.Variacoes.Add(new ProdutoVariacaoViewModel
                {
                    Cor = "",
                    Tamanho = "",
                    Estoque = 0
                });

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
            try
            {
                model.Categorias = await _context.Categorias
                    .OrderBy(c => c.Nome)
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
                    .ToListAsync();

                if (!ModelState.IsValid)
                {
                    return View(model);
                }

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

                if (model.Variacoes != null && model.Variacoes.Any())
                {
                    foreach (var variacaoVM in model.Variacoes)
                    {
                        if (!string.IsNullOrWhiteSpace(variacaoVM.Cor) && !string.IsNullOrWhiteSpace(variacaoVM.Tamanho))
                        {
                            var variacao = new ProdutoVariacao
                            {
                                ProdutoId = produto.Id,
                                Cor = variacaoVM.Cor,
                                Tamanho = variacaoVM.Tamanho,
                                Estoque = variacaoVM.Estoque,
                                SKU = variacaoVM.SKU
                            };
                            _context.ProdutoVariacoes.Add(variacao);
                        }
                    }
                    await _context.SaveChangesAsync();
                }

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

        // ======================= EDITAR PRODUTO =======================
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Imagens)
                    .Include(p => p.Variacoes)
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
                    ImagemAtualUrl = produto.Imagens.FirstOrDefault()?.Url,
                    Variacoes = produto.Variacoes.Select(v => new ProdutoVariacaoViewModel
                    {
                        Id = v.Id,
                        Cor = v.Cor,
                        Tamanho = v.Tamanho,
                        Estoque = v.Estoque,
                        SKU = v.SKU
                    }).ToList()
                };

                if (!model.Variacoes.Any())
                {
                    model.Variacoes.Add(new ProdutoVariacaoViewModel { Cor = "", Tamanho = "", Estoque = 0 });
                }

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
            try
            {
                model.Categorias = await _context.Categorias
                    .OrderBy(c => c.Nome)
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
                    .ToListAsync();

                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var produto = await _context.Produtos
                    .Include(p => p.Imagens)
                    .Include(p => p.Variacoes)
                    .FirstOrDefaultAsync(p => p.Id == model.Id);

                if (produto == null)
                    return NotFound();

                // Atualizar dados básicos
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

                // Atualizar variações
                if (model.Variacoes != null && model.Variacoes.Any())
                {
                    var variacoesAtuaisIds = produto.Variacoes.Select(v => v.Id).ToList();
                    var variacoesManterIds = model.Variacoes.Where(v => v.Id > 0).Select(v => v.Id).ToList();
                    var variacoesRemoverIds = variacoesAtuaisIds.Except(variacoesManterIds).ToList();

                    foreach (var idRemover in variacoesRemoverIds)
                    {
                        var variacaoRemover = produto.Variacoes.FirstOrDefault(v => v.Id == idRemover);
                        if (variacaoRemover != null)
                        {
                            _context.ProdutoVariacoes.Remove(variacaoRemover);
                        }
                    }

                    foreach (var variacaoVM in model.Variacoes)
                    {
                        if (!string.IsNullOrWhiteSpace(variacaoVM.Cor) && !string.IsNullOrWhiteSpace(variacaoVM.Tamanho))
                        {
                            if (variacaoVM.Id > 0)
                            {
                                var variacao = produto.Variacoes.FirstOrDefault(v => v.Id == variacaoVM.Id);
                                if (variacao != null)
                                {
                                    variacao.Cor = variacaoVM.Cor;
                                    variacao.Tamanho = variacaoVM.Tamanho;
                                    variacao.Estoque = variacaoVM.Estoque;
                                    variacao.SKU = variacaoVM.SKU;
                                }
                            }
                            else
                            {
                                var novaVariacao = new ProdutoVariacao
                                {
                                    ProdutoId = produto.Id,
                                    Cor = variacaoVM.Cor,
                                    Tamanho = variacaoVM.Tamanho,
                                    Estoque = variacaoVM.Estoque,
                                    SKU = variacaoVM.SKU
                                };
                                _context.ProdutoVariacoes.Add(novaVariacao);
                            }
                        }
                    }
                }

                // Atualizar imagem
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
            catch (DbUpdateException dbEx)
            {
                TempData["Erro"] = $"Erro ao atualizar produto (banco): {dbEx.InnerException?.Message ?? dbEx.Message}";
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar produto: {ex.Message}";
                return View(model);
            }
        }

        // ======================= REMOVER PRODUTO (GET - Tela de confirmação) =======================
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

        // ======================= EXCLUIR PRODUTO (POST - Confirmar exclusão) =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Imagens)
                    .Include(p => p.Variacoes)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (produto == null)
                    return NotFound();

                // Verificar se o produto possui itens em pedidos (via PedidoItens)
                var possuiItensPedido = await _context.PedidoItens.AnyAsync(pi => pi.ProdutoId == id);
                if (possuiItensPedido)
                {
                    TempData["Erro"] = "Não é possível excluir este produto pois ele possui itens em pedidos. Desative o produto em vez de excluí-lo.";
                    return RedirectToAction(nameof(Index));
                }

                if (produto.Imagens != null && produto.Imagens.Any())
                {
                    _context.ProdutoImagens.RemoveRange(produto.Imagens);
                }

                if (produto.Variacoes != null && produto.Variacoes.Any())
                {
                    _context.ProdutoVariacoes.RemoveRange(produto.Variacoes);
                }

                _context.Produtos.Remove(produto);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Produto excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException dbEx)
            {
                TempData["Erro"] = $"Erro ao excluir produto: {dbEx.InnerException?.Message ?? dbEx.Message}. Se o produto possui pedidos, desative-o em vez de excluir.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao excluir produto: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // ======================= VARIAÇÕES =======================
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