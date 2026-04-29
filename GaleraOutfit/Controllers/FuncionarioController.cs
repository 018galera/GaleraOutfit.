using GaleraOutfit.Data;
using GaleraOutfit.Models;
using GaleraOutfit.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize(Roles = "Funcionario,Admin")]
    public class FuncionarioController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FuncionarioController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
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
                var funcionario = await _userManager.GetUserAsync(User);
                if (funcionario == null) return RedirectToAction("EscolherLogin", "Auth");

                var vendasHoje = await _context.Pedidos
                    .Where(p => p.DataPedido.Date == DateTime.Now.Date)
                    .SumAsync(p => p.Total);
                var vendasSemana = await _context.Pedidos
                    .Where(p => p.DataPedido >= DateTime.Now.AddDays(-7))
                    .SumAsync(p => p.Total);
                var vendasMes = await _context.Pedidos
                    .Where(p => p.DataPedido.Month == DateTime.Now.Month && p.DataPedido.Year == DateTime.Now.Year)
                    .SumAsync(p => p.Total);
                var pedidosPendentes = await _context.Pedidos
                    .CountAsync(p => p.Status == "Confirmado" || p.Status == "Aguardando pagamento");
                var produtosEmEstoque = await _context.ProdutoVariacoes.SumAsync(v => v.Estoque);
                var metaMensal = funcionario.MetaMensal > 0 ? funcionario.MetaMensal : 10000;
                var vendasFuncionarioMes = funcionario.VendasMes;
                var percentualMeta = metaMensal > 0 ? (vendasFuncionarioMes / metaMensal) * 100 : 0;

                ViewBag.NomeFuncionario = funcionario.NomeCompleto;
                ViewBag.VendasHoje = vendasHoje;
                ViewBag.VendasSemana = vendasSemana;
                ViewBag.VendasMes = vendasMes;
                ViewBag.PedidosPendentes = pedidosPendentes;
                ViewBag.ProdutosEstoque = produtosEmEstoque;
                ViewBag.MetaMensal = metaMensal;
                ViewBag.VendasFuncionarioMes = vendasFuncionarioMes;
                ViewBag.PercentualMeta = percentualMeta >= 100 ? 100 : percentualMeta;

                var meses = new List<string>();
                var valores = new List<decimal>();
                for (int i = 5; i >= 0; i--)
                {
                    var data = DateTime.Now.AddMonths(-i);
                    meses.Add(data.ToString("MMM/yyyy"));
                    valores.Add(await _context.Pedidos
                        .Where(p => p.DataPedido.Year == data.Year && p.DataPedido.Month == data.Month)
                        .SumAsync(p => p.Total));
                }
                ViewBag.Meses = System.Text.Json.JsonSerializer.Serialize(meses);
                ViewBag.Valores = System.Text.Json.JsonSerializer.Serialize(valores);

                return View();
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar dashboard: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        // ======================= PEDIDOS =======================
        [HttpGet]
        public async Task<IActionResult> Pedidos()
        {
            try
            {
                var pedidos = await _context.Pedidos
                    .Include(p => p.Itens)
                    .OrderByDescending(p => p.DataPedido)
                    .ToListAsync();
                ViewBag.Pedidos = pedidos;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar pedidos: {ex.Message}";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AtualizarStatusPedido(int id, string status)
        {
            try
            {
                var pedido = await _context.Pedidos.FindAsync(id);
                if (pedido != null)
                {
                    pedido.Status = status;
                    await _context.SaveChangesAsync();
                    TempData["Sucesso"] = "Status do pedido atualizado com sucesso!";
                }
                else
                {
                    TempData["Erro"] = "Pedido não encontrado.";
                }
                return RedirectToAction("Pedidos");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar status: {ex.Message}";
                return RedirectToAction("Pedidos");
            }
        }

        // ======================= ADICIONAR VENDA =======================
        [HttpGet]
        public async Task<IActionResult> AdicionarVenda()
        {
            try
            {
                var produtos = await _context.Produtos
                    .Where(p => p.Ativo)
                    .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Nome })
                    .ToListAsync();

                var model = new RegistrarVendaViewModel
                {
                    Produtos = produtos,
                    Quantidade = 1
                };
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar formulário: {ex.Message}";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarVenda(RegistrarVendaViewModel model)
        {
            try
            {
                var funcionario = await _userManager.GetUserAsync(User);
                if (funcionario == null)
                {
                    TempData["Erro"] = "Funcionário não encontrado.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                var produto = await _context.Produtos
                    .Include(p => p.Variacoes)
                    .FirstOrDefaultAsync(p => p.Id == model.ProdutoId);

                if (produto == null)
                {
                    TempData["Erro"] = "Produto não encontrado";
                    return RedirectToAction("AdicionarVenda");
                }

                var variacao = produto.Variacoes.FirstOrDefault(v => v.Id == model.ProdutoVariacaoId);
                if (variacao == null || variacao.Estoque < model.Quantidade)
                {
                    TempData["Erro"] = "Estoque insuficiente para esta venda.";
                    return RedirectToAction("AdicionarVenda");
                }

                var valorUnitario = produto.PrecoPromocional ?? produto.Preco;
                var valorTotal = valorUnitario * model.Quantidade;

                var pedido = new Pedido
                {
                    UsuarioId = funcionario.Id,
                    NomeCliente = "Venda Direta - " + funcionario.NomeCompleto,
                    Endereco = "Venda presencial",
                    Cidade = "Sistema",
                    Estado = "SP",
                    CEP = "00000-000",
                    MetodoPagamento = "Dinheiro/PIX",
                    Total = valorTotal,
                    Status = "Confirmado",
                    DataPedido = DateTime.Now
                };
                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync();

                _context.PedidoItens.Add(new PedidoItem
                {
                    PedidoId = pedido.Id,
                    ProdutoId = produto.Id,
                    ProdutoVariacaoId = variacao.Id,
                    Quantidade = model.Quantidade,
                    PrecoUnitario = valorUnitario
                });

                variacao.Estoque -= model.Quantidade;
                funcionario.VendasMes += valorTotal;
                await _userManager.UpdateAsync(funcionario);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = $"Venda de R$ {valorTotal:N2} registrada com sucesso!";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao registrar venda: {ex.Message}";
                return RedirectToAction("AdicionarVenda");
            }
        }

        [HttpGet]
        public async Task<JsonResult> ObterVariacoesJson(int produtoId)
        {
            try
            {
                var variacoes = await _context.ProdutoVariacoes
                    .Where(v => v.ProdutoId == produtoId && v.Estoque > 0)
                    .Select(v => new { id = v.Id, texto = v.Cor + " - " + v.Tamanho + " (Estoque: " + v.Estoque + ")" })
                    .ToListAsync();
                return Json(variacoes);
            }
            catch
            {
                return Json(new List<object>());
            }
        }

        // ======================= METAS =======================
        [HttpGet]
        public async Task<IActionResult> Metas()
        {
            try
            {
                var funcionario = await _userManager.GetUserAsync(User);
                if (funcionario == null) return RedirectToAction("EscolherLogin", "Auth");

                ViewBag.MetaMensal = funcionario.MetaMensal > 0 ? funcionario.MetaMensal : 10000;
                ViewBag.VendasMes = funcionario.VendasMes;
                ViewBag.PercentualMeta = funcionario.MetaMensal > 0 ? (funcionario.VendasMes / funcionario.MetaMensal) * 100 : 0;
                ViewBag.Falta = (funcionario.MetaMensal - funcionario.VendasMes) > 0 ? funcionario.MetaMensal - funcionario.VendasMes : 0;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar metas: {ex.Message}";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AtualizarMeta(decimal metaMensal)
        {
            try
            {
                var funcionario = await _userManager.GetUserAsync(User);
                if (funcionario != null)
                {
                    funcionario.MetaMensal = metaMensal;
                    await _userManager.UpdateAsync(funcionario);
                    TempData["Sucesso"] = "Meta atualizada com sucesso!";
                }
                return RedirectToAction("Metas");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar meta: {ex.Message}";
                return RedirectToAction("Metas");
            }
        }

        // ======================= PRODUTOS =======================
        [HttpGet]
        public async Task<IActionResult> Produtos()
        {
            try
            {
                var produtos = await _context.Produtos
                    .Include(p => p.Categoria)
                    .Include(p => p.Imagens)
                    .Include(p => p.Variacoes)
                    .OrderBy(p => p.Nome)
                    .ToListAsync();
                ViewBag.Produtos = produtos;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar produtos: {ex.Message}";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> CriarProduto()
        {
            try
            {
                var categorias = await _context.Categorias
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
                    .ToListAsync();

                var model = new ProdutoViewModel
                {
                    Categorias = categorias,
                    Ativo = true,
                    Variacoes = new List<ProdutoVariacaoViewModel>()
                };

                // Adiciona uma variação padrão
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
                return RedirectToAction("Produtos");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarProduto(ProdutoViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.Categorias = await _context.Categorias
                        .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
                        .ToListAsync();
                    return View(model);
                }

                // Criar o produto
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

                // Salvar as variações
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

                // Salvar a imagem
                if (model.ImagemArquivo != null && model.ImagemArquivo.Length > 0)
                {
                    var pasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "produtos");
                    if (!Directory.Exists(pasta)) Directory.CreateDirectory(pasta);
                    var nome = $"{produto.Id}_{Guid.NewGuid()}{Path.GetExtension(model.ImagemArquivo.FileName)}";
                    var caminho = Path.Combine(pasta, nome);
                    using var stream = new FileStream(caminho, FileMode.Create);
                    await model.ImagemArquivo.CopyToAsync(stream);
                    _context.ProdutoImagens.Add(new ProdutoImagem { ProdutoId = produto.Id, Url = $"/images/produtos/{nome}" });
                    await _context.SaveChangesAsync();
                }

                TempData["Sucesso"] = "Produto criado com sucesso!";
                return RedirectToAction("Produtos");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao criar produto: {ex.Message}";
                return RedirectToAction("Produtos");
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditarProduto(int id)
        {
            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Imagens)
                    .Include(p => p.Variacoes)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (produto == null) return NotFound();

                var categorias = await _context.Categorias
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
                return RedirectToAction("Produtos");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarProduto(ProdutoViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.Categorias = await _context.Categorias
                        .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
                        .ToListAsync();
                    return View(model);
                }

                var produto = await _context.Produtos
                    .Include(p => p.Imagens)
                    .Include(p => p.Variacoes)
                    .FirstOrDefaultAsync(p => p.Id == model.Id);

                if (produto == null) return NotFound();

                // Atualizar dados do produto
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

                // Remover variações antigas
                var variacoesAntigas = await _context.ProdutoVariacoes
                    .Where(v => v.ProdutoId == produto.Id)
                    .ToListAsync();
                _context.ProdutoVariacoes.RemoveRange(variacoesAntigas);

                // Adicionar novas variações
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
                }

                // Atualizar imagem
                if (model.ImagemArquivo != null && model.ImagemArquivo.Length > 0)
                {
                    var pasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "produtos");
                    if (!Directory.Exists(pasta)) Directory.CreateDirectory(pasta);
                    var nome = $"{produto.Id}_{Guid.NewGuid()}{Path.GetExtension(model.ImagemArquivo.FileName)}";
                    var caminho = Path.Combine(pasta, nome);
                    using var stream = new FileStream(caminho, FileMode.Create);
                    await model.ImagemArquivo.CopyToAsync(stream);

                    var imgAntiga = produto.Imagens.FirstOrDefault();
                    if (imgAntiga != null) _context.ProdutoImagens.Remove(imgAntiga);
                    _context.ProdutoImagens.Add(new ProdutoImagem { ProdutoId = produto.Id, Url = $"/images/produtos/{nome}" });
                }

                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Produto atualizado com sucesso!";
                return RedirectToAction("Produtos");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar produto: {ex.Message}";
                return RedirectToAction("Produtos");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirProduto(int id)
        {
            try
            {
                var produto = await _context.Produtos.FindAsync(id);
                if (produto != null)
                {
                    produto.Ativo = false;
                    await _context.SaveChangesAsync();
                    TempData["Sucesso"] = "Produto desativado com sucesso!";
                }
                else
                {
                    TempData["Erro"] = "Produto não encontrado.";
                }
                return RedirectToAction("Produtos");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao desativar produto: {ex.Message}";
                return RedirectToAction("Produtos");
            }
        }
    }
}