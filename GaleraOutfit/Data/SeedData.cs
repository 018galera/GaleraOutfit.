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

            await context.Database.MigrateAsync();

            string[] roles = { "Admin", "Funcionario", "Cliente" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // =========================
            // CATEGORIAS
            // =========================
            if (!await context.Categorias.AnyAsync())
            {
                context.Categorias.AddRange(
                    new Categoria { Nome = "Moletom", Descricao = "Moletons e peças de inverno" },
                    new Categoria { Nome = "Tênis", Descricao = "Calçados urbanos e esportivos" },
                    new Categoria { Nome = "Short", Descricao = "Shorts e bermudas" },
                    new Categoria { Nome = "Calça", Descricao = "Calças casuais e premium" },
                    new Categoria { Nome = "Acessório", Descricao = "Bonés, óculos e complementos" }
                );

                await context.SaveChangesAsync();
            }

            // =========================
            // USUÁRIOS PADRÃO
            // =========================
            var adminEmail = "admin@galera.com";
            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    NomeCompleto = "Administrador",
                    EmailConfirmed = true,
                    Pontos = 0,
                    EhFuncionario = false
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
                    Pontos = 0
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
                    Pontos = 100,
                    EhFuncionario = false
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

            // =========================
            // PRODUTOS FIXOS INICIAIS
            // =========================
            if (!await context.Produtos.AnyAsync())
            {
                var categorias = await context.Categorias.ToDictionaryAsync(c => c.Nome, c => c.Id);

                var produtos = new List<Produto>
                {
                    new Produto
                    {
                        Nome = "Moletom Dark Premium",
                        DescricaoCurta = "Moletom escuro premium com estética urbana.",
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
                        DescricaoCurta = "Tênis urbano com design impactante.",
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
                        Nome = "Short Black Vision",
                        DescricaoCurta = "Short versátil com visual minimalista dark.",
                        DescricaoCompleta = "Short premium com tecido leve e confortável, ideal para composições casuais e modernas.",
                        Preco = 99.90m,
                        PrecoPromocional = null,
                        Destaque = false,
                        Oferta = false,
                        Ativo = true,
                        Genero = "Masculino",
                        CategoriaId = categorias["Short"]
                    },
                    new Produto
                    {
                        Nome = "Calça Slim Midnight",
                        DescricaoCurta = "Calça slim com acabamento elegante.",
                        DescricaoCompleta = "Calça de modelagem slim, visual premium e design alinhado com a identidade dark da marca.",
                        Preco = 179.90m,
                        PrecoPromocional = 149.90m,
                        Destaque = true,
                        Oferta = true,
                        Ativo = true,
                        Genero = "Unissex",
                        CategoriaId = categorias["Calça"]
                    },
                    new Produto
                    {
                        Nome = "Boné Style Black",
                        DescricaoCurta = "Boné premium com visual marcante.",
                        DescricaoCompleta = "Boné estiloso, leve e confortável, ideal para complementar o outfit da marca.",Preco = 59.90m,
                        PrecoPromocional = null,
                        Destaque = false,
                        Oferta = false,
                        Ativo = true,
                        Genero = "Unissex",
                        CategoriaId = categorias["Acessório"]
                    }
                };

                context.Produtos.AddRange(produtos);
                await context.SaveChangesAsync();

                // =========================
                // IMAGENS DOS PRODUTOS
                // =========================
                var produtoMoletom = produtos[0];
                var produtoTenis = produtos[1];
                var produtoShort = produtos[2];
                var produtoCalca = produtos[3];
                var produtoBone = produtos[4];

                context.ProdutoImagens.AddRange(
                    new ProdutoImagem
                    {
                        ProdutoId = produtoMoletom.Id,
                        Url = "/images/produtos/default-moletom.jpg"
                    },
                    new ProdutoImagem
                    {
                        ProdutoId = produtoTenis.Id,
                        Url = "/images/produtos/default-tenis.jpg"
                    },
                    new ProdutoImagem
                    {
                        ProdutoId = produtoShort.Id,
                        Url = "/images/produtos/default-short.jpg"
                    },
                    new ProdutoImagem
                    {
                        ProdutoId = produtoCalca.Id,
                        Url = "/images/produtos/default-calca.jpg"
                    },
                    new ProdutoImagem
                    {
                        ProdutoId = produtoBone.Id,
                        Url = "/images/produtos/default-bone.jpg"
                    }
                );

                // =========================
                // VARIAÇÕES / ESTOQUE
                // =========================
                context.ProdutoVariacoes.AddRange(
                    new ProdutoVariacao
                    {
                        ProdutoId = produtoMoletom.Id,
                        Cor = "Preto",
                        Tamanho = "M",
                        Estoque = 8,
                        SKU = "MOLE-DARK-PRETO-M"
                    },
                    new ProdutoVariacao
                    {
                        ProdutoId = produtoMoletom.Id,
                        Cor = "Preto",
                        Tamanho = "G",
                        Estoque = 5,
                        SKU = "MOLE-DARK-PRETO-G"
                    },
                    new ProdutoVariacao
                    {
                        ProdutoId = produtoTenis.Id,
                        Cor = "Preto",
                        Tamanho = "40",
                        Estoque = 6,
                        SKU = "TENIS-SHADOW-40"
                    },
                    new ProdutoVariacao
                    {
                        ProdutoId = produtoTenis.Id,
                        Cor = "Preto",
                        Tamanho = "41",
                        Estoque = 4,
                        SKU = "TENIS-SHADOW-41"
                    },
                    new ProdutoVariacao
                    {
                        ProdutoId = produtoShort.Id,
                        Cor = "Preto",
                        Tamanho = "M",
                        Estoque = 10,
                        SKU = "SHORT-BLACK-M"
                    },
                    new ProdutoVariacao
                    {
                        ProdutoId = produtoShort.Id,
                        Cor = "Preto",
                        Tamanho = "G",
                        Estoque = 7,
                        SKU = "SHORT-BLACK-G"
                    },
                    new ProdutoVariacao
                    {
                        ProdutoId = produtoCalca.Id,
                        Cor = "Preto",
                        Tamanho = "38",
                        Estoque = 6,
                        SKU = "CALCA-MIDNIGHT-38"
                    },
                    new ProdutoVariacao
                    {
                        ProdutoId = produtoCalca.Id,
                        Cor = "Preto",
                        Tamanho = "40",
                        Estoque = 5,
                        SKU = "CALCA-MIDNIGHT-40"
                    },
                    new ProdutoVariacao
                    {
                        ProdutoId = produtoBone.Id,
                        Cor = "Preto",
                        Tamanho = "Único",
                        Estoque = 15,
                        SKU = "BONE-BLACK-UN"
                    }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}