using GaleraOutfit.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Data
{
    public static class SeedData
    {
        public static async Task Inicializar(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Aplica migrações pendentes
            await context.Database.MigrateAsync();

            // ======================= CRIAÇÃO DE ROLES =======================
            string[] roles = { "Admin", "Funcionario", "Cliente" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // ======================= CATEGORIAS =======================
            if (!await context.Categorias.AnyAsync())
            {
                context.Categorias.AddRange(
                    new Categoria { Nome = "Moletom", Descricao = "Moletons e peças de inverno" },
                    new Categoria { Nome = "Tênis", Descricao = "Calçados urbanos e esportivos" },
                    new Categoria { Nome = "Short", Descricao = "Shorts e bermudas" },
                    new Categoria { Nome = "Calça", Descricao = "Calças casuais e premium" },
                    new Categoria { Nome = "Acessório", Descricao = "Bonés, óculos e complementos" },
                    new Categoria { Nome = "Camiseta", Descricao = "Camisetas casuais e esportivas" }
                );
                await context.SaveChangesAsync();
            }

            // ======================= USUÁRIO ADMIN =======================
            var adminEmail = "admin@galera.com";
            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    NomeCompleto = "Administrador Master",
                    EmailConfirmed = true,
                    Pontos = 1000,
                    EhFuncionario = false,
                    MetaMensal = 50000,
                    VendasMes = 0,
                    UltimoLoginBonus = null
                };

                var resultadoAdmin = await userManager.CreateAsync(admin, "Admin123!");
                if (resultadoAdmin.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
            else if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // ======================= USUÁRIO FUNCIONÁRIO =======================
            var funcionarioEmail = "funcionario@galera.com";
            var funcionario = await userManager.FindByEmailAsync(funcionarioEmail);

            if (funcionario == null)
            {
                funcionario = new ApplicationUser
                {
                    UserName = funcionarioEmail,
                    Email = funcionarioEmail,
                    NomeCompleto = "Funcionário Teste",
                    EmailConfirmed = true,
                    EhFuncionario = true,
                    MetaMensal = 10000,
                    VendasMes = 0,
                    Pontos = 500,
                    UltimoLoginBonus = null
                };

                var resultadoFuncionario = await userManager.CreateAsync(funcionario, "Func123!");
                if (resultadoFuncionario.Succeeded)
                {
                    await userManager.AddToRoleAsync(funcionario, "Funcionario");
                }
            }
            else if (!await userManager.IsInRoleAsync(funcionario, "Funcionario"))
            {
                await userManager.AddToRoleAsync(funcionario, "Funcionario");
            }

            // ======================= USUÁRIO CLIENTE =======================
            var clienteEmail = "cliente@galera.com";
            var cliente = await userManager.FindByEmailAsync(clienteEmail);

            if (cliente == null)
            {
                cliente = new ApplicationUser
                {
                    UserName = clienteEmail,
                    Email = clienteEmail,
                    NomeCompleto = "Cliente Teste",
                    EmailConfirmed = true,
                    Pontos = 250,
                    EhFuncionario = false,
                    MetaMensal = 0,
                    VendasMes = 0,
                    UltimoLoginBonus = null
                };

                var resultadoCliente = await userManager.CreateAsync(cliente, "Cliente123!");
                if (resultadoCliente.Succeeded)
                {
                    await userManager.AddToRoleAsync(cliente, "Cliente");
                }
            }
            else if (!await userManager.IsInRoleAsync(cliente, "Cliente"))
            {
                await userManager.AddToRoleAsync(cliente, "Cliente");
            }

            // ======================= RECOMPENSAS =======================
            if (!await context.Recompensas.AnyAsync())
            {
                var recompensas = new List<Recompensa>
                {
                    new Recompensa { Nome = "Vale Presente R$50", Descricao = "Válido para toda a loja", PontosNecessarios = 500, Ativo = true, ImagemUrl = "" },
                    new Recompensa { Nome = "Cupom 10% Off", Descricao = "Desconto de 10% em toda loja", PontosNecessarios = 300, Ativo = true, ImagemUrl = "" },
                    new Recompensa { Nome = "Cupom 20% Off", Descricao = "Desconto máximo de 20%", PontosNecessarios = 800, Ativo = true, ImagemUrl = "" },
                    new Recompensa { Nome = "Frete Grátis", Descricao = "Frete grátis para qualquer lugar", PontosNecessarios = 400, Ativo = true, ImagemUrl = "" },
                    new Recompensa { Nome = "Boné Premium", Descricao = "Boné exclusivo da marca", PontosNecessarios = 1000, Ativo = true, ImagemUrl = "" },
                    new Recompensa { Nome = "Camiseta Exclusiva", Descricao = "Camiseta edição limitada", PontosNecessarios = 1500, Ativo = true, ImagemUrl = "" }
                };
                await context.Recompensas.AddRangeAsync(recompensas);
                await context.SaveChangesAsync();
            }

            // ======================= PRODUTOS =======================
            if (!await context.Produtos.AnyAsync())
            {
                var categorias = await context.Categorias.ToDictionaryAsync(c => c.Nome, c => c.Id);

                var produtos = new List<Produto>
                {
                    new Produto
                    {
                        Nome = "Moletom Dark Premium",
                        DescricaoCurta = "Moletom pixado premium com estética urbana.",
                        DescricaoCompleta = "Moletom premium com acabamento reforçado, visual dark fashion e caimento moderno para uso casual e lifestyle.",
                        Preco = 199.90m,
                        PrecoPromocional = 169.90m,
                        Destaque = true,
                        Oferta = true,
                        Ativo = true,
                        Genero = "Unissex",
                        CategoriaId = categorias["Moletom"]
                    },
                    new Produto
                    {
                        Nome = "Tênis Street Shadow",
                        DescricaoCurta = "Tênis Nike Cactus Jack edição especial.",
                        DescricaoCompleta = "Tênis street com pegada premium, conforto interno e visual moderno para compor looks urbanos.",
                        Preco = 289.90m,
                        PrecoPromocional = 249.90m,
                        Destaque = true,
                        Oferta = true,
                        Ativo = true,
                        Genero = "Unissex",
                        CategoriaId = categorias["Tênis"]
                    },
                    new Produto
                    {
                        Nome = "Dry Fit Preta",
                        DescricaoCurta = "Camiseta Dry Fit preta para treino.",
                        DescricaoCompleta = "Camiseta Dry Fit premium, ideal para atividades físicas e uso diário.",
                        Preco = 89.90m,
                        PrecoPromocional = 69.90m,
                        Destaque = true,
                        Oferta = true,
                        Ativo = true,
                        Genero = "Masculino",
                        CategoriaId = categorias["Camiseta"]
                    },
                    new Produto
                    {
                        Nome = "Dry Fit Branca",
                        DescricaoCurta = "Camiseta Dry Fit branca para treino.",
                        DescricaoCompleta = "Camiseta Dry Fit premium, ideal para atividades físicas e uso diário.",
                        Preco = 89.90m,
                        PrecoPromocional = 69.90m,
                        Destaque = true,
                        Oferta = true,
                        Ativo = true,
                        Genero = "Masculino",
                        CategoriaId = categorias["Camiseta"]
                    },
                    new Produto
                    {
                        Nome = "Oversized Preta",
                        DescricaoCurta = "Camiseta oversized preta estilo streetwear.",
                        DescricaoCompleta = "Camiseta oversized com design moderno e caimento largo, perfeita para looks urbanos.",
                        Preco = 109.90m,
                        PrecoPromocional = 89.90m,
                        Destaque = true,
                        Oferta = true,
                        Ativo = true,
                        Genero = "Unissex",
                        CategoriaId = categorias["Camiseta"]
                    },
                    new Produto
                    {
                        Nome = "Moletom Branco",
                        DescricaoCurta = "Moletom branco premium estilo casual.",
                        DescricaoCompleta = "Moletom branco com tecido macio e design minimalista para uso diário.",
                        Preco = 189.90m,
                        PrecoPromocional = 159.90m,
                        Destaque = true,
                        Oferta = true,
                        Ativo = true,
                        Genero = "Unissex",
                        CategoriaId = categorias["Moletom"]
                    },
                    new Produto
                    {
                        Nome = "Tênis Air Max Branco",
                        DescricaoCurta = "Tênis Air Max branco edição limitada.",
                        DescricaoCompleta = "Tênis Air Max com design elegante, conforto premium e estilo urbano.",
                        Preco = 399.90m,
                        PrecoPromocional = 349.90m,
                        Destaque = true,
                        Oferta = true,
                        Ativo = true,
                        Genero = "Unissex",
                        CategoriaId = categorias["Tênis"]
                    }
                };

                await context.Produtos.AddRangeAsync(produtos);
                await context.SaveChangesAsync();

                // ======================= IMAGENS DOS PRODUTOS (COM SEUS ARQUIVOS) =======================
                var produtoMoletomPixado = produtos[0];
                var produtoCactus = produtos[1];
                var produtoDryFitPreta = produtos[2];
                var produtoDryFitBranca = produtos[3];
                var produtoOversized = produtos[4];
                var produtoMoletomBranco = produtos[5];
                var produtoAirMax = produtos[6];

                var imagens = new List<ProdutoImagem>
                {
                    new ProdutoImagem { ProdutoId = produtoMoletomPixado.Id, Url = "/images/produtos/moletompixado.jpg" },
                    new ProdutoImagem { ProdutoId = produtoCactus.Id, Url = "/images/produtos/cactus.jpg" },
                    new ProdutoImagem { ProdutoId = produtoDryFitPreta.Id, Url = "/images/produtos/drypreta.jpg" },
                    new ProdutoImagem { ProdutoId = produtoDryFitBranca.Id, Url = "/images/produtos/drybranca.jpg" },
                    new ProdutoImagem { ProdutoId = produtoOversized.Id, Url = "/images/produtos/over.jpg" },
                    new ProdutoImagem { ProdutoId = produtoMoletomBranco.Id, Url = "/images/produtos/moletombranco.jpg" },
                    new ProdutoImagem { ProdutoId = produtoAirMax.Id, Url = "/images/produtos/armax.jpg" }
                };

                await context.ProdutoImagens.AddRangeAsync(imagens);
                await context.SaveChangesAsync();

                // ======================= VARIAÇÕES / ESTOQUE =======================
                var variacoes = new List<ProdutoVariacao>
                {
                    // Moletom Pixado
                    new ProdutoVariacao { ProdutoId = produtoMoletomPixado.Id, Cor = "Preto", Tamanho = "P", Estoque = 5, SKU = "MOLE-PIXADO-P" },
                    new ProdutoVariacao { ProdutoId = produtoMoletomPixado.Id, Cor = "Preto", Tamanho = "M", Estoque = 8, SKU = "MOLE-PIXADO-M" },
                    new ProdutoVariacao { ProdutoId = produtoMoletomPixado.Id, Cor = "Preto", Tamanho = "G", Estoque = 6, SKU = "MOLE-PIXADO-G" },
                    new ProdutoVariacao { ProdutoId = produtoMoletomPixado.Id, Cor = "Cinza", Tamanho = "M", Estoque = 4, SKU = "MOLE-PIXADO-CINZA-M" },

                    // Tênis Cactus
                    new ProdutoVariacao { ProdutoId = produtoCactus.Id, Cor = "Marrom", Tamanho = "39", Estoque = 5, SKU = "TENIS-CACTUS-39" },
                    new ProdutoVariacao { ProdutoId = produtoCactus.Id, Cor = "Marrom", Tamanho = "40", Estoque = 6, SKU = "TENIS-CACTUS-40" },
                    new ProdutoVariacao { ProdutoId = produtoCactus.Id, Cor = "Marrom", Tamanho = "41", Estoque = 4, SKU = "TENIS-CACTUS-41" },

                    // Dry Fit Preta
                    new ProdutoVariacao { ProdutoId = produtoDryFitPreta.Id, Cor = "Preto", Tamanho = "P", Estoque = 10, SKU = "DRY-PRETO-P" },
                    new ProdutoVariacao { ProdutoId = produtoDryFitPreta.Id, Cor = "Preto", Tamanho = "M", Estoque = 12, SKU = "DRY-PRETO-M" },
                    new ProdutoVariacao { ProdutoId = produtoDryFitPreta.Id, Cor = "Preto", Tamanho = "G", Estoque = 8, SKU = "DRY-PRETO-G" },

                    // Dry Fit Branca
                    new ProdutoVariacao { ProdutoId = produtoDryFitBranca.Id, Cor = "Branco", Tamanho = "P", Estoque = 10, SKU = "DRY-BRANCO-P" },
                    new ProdutoVariacao { ProdutoId = produtoDryFitBranca.Id, Cor = "Branco", Tamanho = "M", Estoque = 12, SKU = "DRY-BRANCO-M" },
                    new ProdutoVariacao { ProdutoId = produtoDryFitBranca.Id, Cor = "Branco", Tamanho = "G", Estoque = 8, SKU = "DRY-BRANCO-G" },

                    // Oversized
                    new ProdutoVariacao { ProdutoId = produtoOversized.Id, Cor = "Preto", Tamanho = "M", Estoque = 15, SKU = "OVER-M" },
                    new ProdutoVariacao { ProdutoId = produtoOversized.Id, Cor = "Preto", Tamanho = "G", Estoque = 12, SKU = "OVER-G" },
                    new ProdutoVariacao { ProdutoId = produtoOversized.Id, Cor = "Preto", Tamanho = "GG", Estoque = 8, SKU = "OVER-GG" },

                    // Moletom Branco
                    new ProdutoVariacao { ProdutoId = produtoMoletomBranco.Id, Cor = "Branco", Tamanho = "P", Estoque = 5, SKU = "MOLE-BRANCO-P" },
                    new ProdutoVariacao { ProdutoId = produtoMoletomBranco.Id, Cor = "Branco", Tamanho = "M", Estoque = 7, SKU = "MOLE-BRANCO-M" },
                    new ProdutoVariacao { ProdutoId = produtoMoletomBranco.Id, Cor = "Branco", Tamanho = "G", Estoque = 6, SKU = "MOLE-BRANCO-G" },

                    // Tênis Air Max
                    new ProdutoVariacao { ProdutoId = produtoAirMax.Id, Cor = "Branco", Tamanho = "39", Estoque = 5, SKU = "AIRMAX-39" },
                    new ProdutoVariacao { ProdutoId = produtoAirMax.Id, Cor = "Branco", Tamanho = "40", Estoque = 6, SKU = "AIRMAX-40" },
                    new ProdutoVariacao { ProdutoId = produtoAirMax.Id, Cor = "Branco", Tamanho = "41", Estoque = 4, SKU = "AIRMAX-41" },
                    new ProdutoVariacao { ProdutoId = produtoAirMax.Id, Cor = "Preto", Tamanho = "40", Estoque = 3, SKU = "AIRMAX-PRETO-40" }
                };

                await context.ProdutoVariacoes.AddRangeAsync(variacoes);
                await context.SaveChangesAsync();
            }
        }
    }
}