using GaleraOutfit.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; } = null!;
        public DbSet<Produto> Produtos { get; set; } = null!;
        public DbSet<ProdutoVariacao> ProdutoVariacoes { get; set; } = null!;
        public DbSet<ProdutoImagem> ProdutoImagens { get; set; } = null!;
        public DbSet<CarrinhoItem> CarrinhoItens { get; set; } = null!;
        public DbSet<Pedido> Pedidos { get; set; } = null!;
        public DbSet<PedidoItem> PedidoItens { get; set; } = null!;
        public DbSet<PontoHistorico> PontosHistoricos { get; set; } = null!;
        public DbSet<GiroRoleta> GirosRoleta { get; set; } = null!;
        public DbSet<Recompensa> Recompensas { get; set; } = null!;
        public DbSet<ResgateRecompensa> ResgatesRecompensas { get; set; } = null!;
        public DbSet<IdeiaUsuario> IdeiasUsuarios { get; set; } = null!;
        public DbSet<ChatMensagem> ChatMensagens { get; set; } = null!;
        public DbSet<JogadaBlackjack> JogadasBlackjack { get; set; } = null!;

        // ======================= CUPONS =======================
        public DbSet<CupomDesconto> CuponsDesconto { get; set; } = null!;
        public DbSet<CupomUso> CuponsUso { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Chat
            builder.Entity<ChatMensagem>()
                .HasOne(c => c.Remetente)
                .WithMany()
                .HasForeignKey(c => c.RemetenteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ChatMensagem>()
                .HasOne(c => c.Destinatario)
                .WithMany()
                .HasForeignKey(c => c.DestinatarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Carrinho
            builder.Entity<CarrinhoItem>()
                .HasOne(c => c.Produto)
                .WithMany()
                .HasForeignKey(c => c.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CarrinhoItem>()
                .HasOne(c => c.ProdutoVariacao)
                .WithMany()
                .HasForeignKey(c => c.ProdutoVariacaoId)
                .OnDelete(DeleteBehavior.Restrict);

            // PedidoItem
            builder.Entity<PedidoItem>()
                .HasOne(p => p.Produto)
                .WithMany()
                .HasForeignKey(p => p.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PedidoItem>()
                .HasOne(p => p.ProdutoVariacao)
                .WithMany()
                .HasForeignKey(p => p.ProdutoVariacaoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Blackjack
            builder.Entity<JogadaBlackjack>(entity =>
            {
                entity.ToTable("JogadasBlackjack");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Aposta).IsRequired();
                entity.Property(e => e.PontosGanhos).IsRequired();
                entity.Property(e => e.Ganhou).IsRequired();
                entity.Property(e => e.DataJogada).HasDefaultValueSql("GETDATE()");
                entity.HasOne(e => e.Usuario)
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // CupomDesconto
            builder.Entity<CupomDesconto>(entity =>
            {
                entity.ToTable("CuponsDesconto");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Codigo).IsUnique();
                entity.Property(e => e.Codigo).IsRequired().HasMaxLength(50);
                entity.Property(e => e.TipoDesconto).IsRequired().HasMaxLength(20);
                entity.Property(e => e.ValorDesconto).HasPrecision(18, 2);
                entity.Property(e => e.ValorMinimo).HasPrecision(18, 2);
                entity.Property(e => e.DataCriacao).HasDefaultValueSql("GETDATE()");
            });

            // CupomUso
            builder.Entity<CupomUso>(entity =>
            {
                entity.ToTable("CuponsUso");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ValorDescontoAplicado).HasPrecision(18, 2);
                entity.Property(e => e.DataUso).HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.Cupom)
                    .WithMany(e => e.Usos)
                    .HasForeignKey(e => e.CupomId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Usuario)
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Pedido)
                    .WithMany()
                    .HasForeignKey(e => e.PedidoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}