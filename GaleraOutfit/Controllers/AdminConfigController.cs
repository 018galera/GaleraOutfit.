using GaleraOutfit.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GaleraOutfit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminConfigController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminConfigController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SalvarFrete(decimal valorFrete, decimal freteGratisMinimo)
        {
            try
            {
                var config = await CarregarConfiguracoes();
                config.ValorFrete = valorFrete;
                config.FreteGratisMinimo = freteGratisMinimo;
                await SalvarConfiguracoes(config);

                TempData["Sucesso"] = "Configuração de frete salva com sucesso!";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao salvar: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SalvarPontos(decimal pontosPorReal, int pontosLoginDiario)
        {
            try
            {
                var config = await CarregarConfiguracoes();
                config.PontosPorReal = pontosPorReal;
                config.PontosLoginDiario = pontosLoginDiario;
                await SalvarConfiguracoes(config);

                TempData["Sucesso"] = "Configuração de pontos salva com sucesso!";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao salvar: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SalvarEmail(string emailNotificacao, bool notificarNovosPedidos)
        {
            try
            {
                var config = await CarregarConfiguracoes();
                config.EmailNotificacao = emailNotificacao;
                config.NotificarNovosPedidos = notificarNovosPedidos;
                await SalvarConfiguracoes(config);

                TempData["Sucesso"] = "Configuração de e-mail salva com sucesso!";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao salvar: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SalvarManutencao(bool modoManutencao, string mensagemManutencao)
        {
            try
            {
                var config = await CarregarConfiguracoes();
                config.ModoManutencao = modoManutencao;
                config.MensagemManutencao = mensagemManutencao;
                await SalvarConfiguracoes(config);

                TempData["Sucesso"] = modoManutencao ? "Modo manutenção ativado!" : "Modo manutenção desativado!";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao salvar: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ExportarBackup()
        {
            try
            {
                var produtos = await _context.Produtos.ToListAsync();
                var pedidos = await _context.Pedidos.ToListAsync();
                var usuarios = await _context.Users.ToListAsync();
                var categorias = await _context.Categorias.ToListAsync();

                var backup = new
                {
                    DataExportacao = DateTime.Now,
                    Produtos = produtos,
                    Pedidos = pedidos,
                    Usuarios = usuarios.Select(u => new { u.Id, u.Email, u.NomeCompleto, u.Pontos, u.MetaMensal, u.VendasMes }),
                    Categorias = categorias
                };

                var json = JsonSerializer.Serialize(backup, new JsonSerializerOptions { WriteIndented = true });
                var bytes = System.Text.Encoding.UTF8.GetBytes(json);

                return File(bytes, "application/json", $"backup_galeraoutfit_{DateTime.Now:yyyyMMdd_HHmmss}.json");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao exportar backup: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<JsonResult> LimparCache()
        {
            try
            {
                var configPath = Path.Combine(_env.ContentRootPath, "App_Data", "cache_clean.txt");
                var dirPath = Path.GetDirectoryName(configPath);
                if (!Directory.Exists(dirPath)) Directory.CreateDirectory(dirPath);

                await System.IO.File.WriteAllTextAsync(configPath, DateTime.Now.ToString());

                return Json(new { mensagem = "Cache limpo com sucesso!" });
            }
            catch (Exception ex)
            {
                return Json(new { mensagem = $"Erro: {ex.Message}" });
            }
        }

        // ======================= MÉTODOS PRIVADOS =======================
        private async Task<Configuracoes> CarregarConfiguracoes()
        {
            var configPath = Path.Combine(_env.ContentRootPath, "App_Data", "config.json");
            var dirPath = Path.GetDirectoryName(configPath);
            if (!Directory.Exists(dirPath)) Directory.CreateDirectory(dirPath);

            if (System.IO.File.Exists(configPath))
            {
                var json = await System.IO.File.ReadAllTextAsync(configPath);
                return JsonSerializer.Deserialize<Configuracoes>(json) ?? new Configuracoes();
            }

            return new Configuracoes();
        }

        private async Task SalvarConfiguracoes(Configuracoes config)
        {
            var configPath = Path.Combine(_env.ContentRootPath, "App_Data", "config.json");
            var dirPath = Path.GetDirectoryName(configPath);
            if (!Directory.Exists(dirPath)) Directory.CreateDirectory(dirPath);

            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(configPath, json);
        }
    }

    public class Configuracoes
    {
        public decimal ValorFrete { get; set; } = 15.90m;
        public decimal FreteGratisMinimo { get; set; } = 150.00m;
        public decimal PontosPorReal { get; set; } = 0.1m;
        public int PontosLoginDiario { get; set; } = 10;
        public string? EmailNotificacao { get; set; }
        public bool NotificarNovosPedidos { get; set; } = true;
        public bool ModoManutencao { get; set; } = false;
        public string? MensagemManutencao { get; set; }
    }
}   