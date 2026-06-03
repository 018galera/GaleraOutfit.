using GaleraOutfit.Data;
using GaleraOutfit.Models;
using GaleraOutfit.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly PontosService _pontosService;
        private readonly ViaCepService _viaCepService; // ADICIONADO: Serviço ViaCEP

        public CheckoutController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            PontosService pontosService,
            ViaCepService viaCepService) // ADICIONADO: Injeção do ViaCepService
        {
            _context = context;
            _userManager = userManager;
            _pontosService = pontosService;
            _viaCepService = viaCepService; // ADICIONADO
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    TempData["Erro"] = "Faça login para continuar.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                var carrinho = await _context.CarrinhoItens
                    .Include(c => c.Produto)
                        .ThenInclude(p => p!.Imagens)
                    .Include(c => c.ProdutoVariacao)
                    .Where(c => c.UsuarioId == usuario.Id)
                    .ToListAsync();

                if (carrinho == null || !carrinho.Any())
                {
                    TempData["Erro"] = "Seu carrinho está vazio. Adicione produtos antes de finalizar a compra.";
                    return RedirectToAction("Index", "Carrinho");
                }

                // Calcula o total para exibir
                decimal total = 0;
                foreach (var item in carrinho)
                {
                    var preco = item.Produto?.PrecoPromocional ?? item.Produto?.Preco ?? 0;
                    total += preco * item.Quantidade;
                }

                ViewBag.Itens = carrinho;
                ViewBag.Total = total;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar checkout: {ex.Message}";
                return RedirectToAction("Index", "Carrinho");
            }
        }

        // ======================= NOVO MÉTODO: BUSCAR ENDEREÇO POR CEP =======================
        [HttpPost]
        public async Task<IActionResult> BuscarEnderecoPorCep(string cep)
        {
            if (string.IsNullOrWhiteSpace(cep))
                return Json(new { success = false, message = "CEP inválido!" });

            var endereco = await _viaCepService.BuscarEnderecoPorCep(cep);

            if (endereco == null)
                return Json(new { success = false, message = "CEP não encontrado!" });

            return Json(new
            {
                success = true,
                logradouro = endereco.Logradouro ?? "",
                bairro = endereco.Bairro ?? "",
                cidade = endereco.Localidade ?? "",
                estado = endereco.Uf ?? ""
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Finalizar(
            string nome,
            string endereco,
            string cidade,
            string estado,
            string cep,
            string metodoPagamento)
        {
            try
            {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    TempData["Erro"] = "Faça login para continuar.";
                    return RedirectToAction("EscolherLogin", "Auth");
                }

                var carrinho = await _context.CarrinhoItens
                    .Include(c => c.Produto)
                    .Include(c => c.ProdutoVariacao)
                    .Where(c => c.UsuarioId == usuario.Id)
                    .ToListAsync();

                if (carrinho == null || !carrinho.Any())
                {
                    TempData["Erro"] = "Carrinho vazio. Adicione produtos antes de finalizar.";
                    return RedirectToAction("Index", "Carrinho");
                }

                // Validação dos campos obrigatórios
                if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(endereco) ||
                    string.IsNullOrWhiteSpace(cidade) || string.IsNullOrWhiteSpace(estado) ||
                    string.IsNullOrWhiteSpace(cep) || string.IsNullOrWhiteSpace(metodoPagamento))
                {
                    TempData["Erro"] = "Preencha todos os campos obrigatórios.";
                    ViewBag.Itens = carrinho;
                    ViewBag.Total = carrinho.Sum(i => (i.Produto?.PrecoPromocional ?? i.Produto?.Preco ?? 0) * i.Quantidade);
                    return View("Index");
                }

                decimal total = 0;

                // Verifica estoque e calcula total
                foreach (var item in carrinho)
                {
                    if (item.Produto == null || item.ProdutoVariacao == null)
                    {
                        TempData["Erro"] = "Há itens inválidos no carrinho.";
                        ViewBag.Itens = carrinho;
                        return View("Index");
                    }

                    if (item.ProdutoVariacao.Estoque < item.Quantidade)
                    {
                        TempData["Erro"] = $"O produto {item.Produto.Nome} não possui estoque suficiente (disponível: {item.ProdutoVariacao.Estoque}).";
                        ViewBag.Itens = carrinho;
                        return View("Index");
                    }

                    var preco = item.Produto.PrecoPromocional ?? item.Produto.Preco;
                    total += preco * item.Quantidade;
                }

                // Aplica desconto baseado no método de pagamento
                decimal desconto = 0;
                if (metodoPagamento == "PIX")
                {
                    desconto = total * 0.10m;
                    total -= desconto;
                }
                else if (metodoPagamento == "Boleto")
                {
                    desconto = total * 0.05m;
                    total -= desconto;
                }

                // Cria o pedido (sem o campo Bairro)
                var pedido = new Pedido
                {
                    UsuarioId = usuario.Id,
                    NomeCliente = nome,
                    Endereco = endereco,
                    Cidade = cidade,
                    Estado = estado.ToUpper(),
                    CEP = cep,
                    MetodoPagamento = metodoPagamento,
                    Total = total,
                    Status = "Confirmado",
                    DataPedido = DateTime.Now
                };

                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync();

                // Adiciona os itens do pedido e atualiza estoque
                foreach (var item in carrinho)
                {
                    var preco = item.Produto.PrecoPromocional ?? item.Produto.Preco;

                    var pedidoItem = new PedidoItem
                    {
                        PedidoId = pedido.Id,
                        ProdutoId = item.ProdutoId,
                        ProdutoVariacaoId = item.ProdutoVariacaoId,
                        Quantidade = item.Quantidade,
                        PrecoUnitario = preco
                    };

                    _context.PedidoItens.Add(pedidoItem);
                    item.ProdutoVariacao.Estoque -= item.Quantidade;
                }

                // Remove os itens do carrinho
                _context.CarrinhoItens.RemoveRange(carrinho);
                await _context.SaveChangesAsync();

                // Adiciona pontos ao usuário
                int pontosGanhos = (int)(total / 10);
                if (pontosGanhos > 0)
                {
                    await _pontosService.AdicionarPontosAsync(usuario.Id, pontosGanhos, $"Compra realizada - Pedido #{pedido.Id}");
                }

                TempData["PedidoId"] = pedido.Id;
                TempData["PontosGanhos"] = pontosGanhos;
                TempData["Sucesso"] = $"Pedido #{pedido.Id} realizado com sucesso! Você ganhou {pontosGanhos} pontos.";

                if (desconto > 0)
                {
                    TempData["Sucesso"] += $" Desconto de {(metodoPagamento == "PIX" ? "10%" : "5%")} aplicado: R$ {desconto:N2}.";
                }

                return RedirectToAction(nameof(Sucesso));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao finalizar pedido: {ex.Message}";
                return RedirectToAction("Index", "Carrinho");
            }
        }

        [HttpGet]
        public IActionResult Sucesso()
        {
            if (TempData["PedidoId"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
    }
}