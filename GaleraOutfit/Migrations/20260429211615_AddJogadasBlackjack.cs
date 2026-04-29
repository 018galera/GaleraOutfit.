using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GaleraOutfit.Migrations
{
    /// <inheritdoc />
    public partial class AddJogadasBlackjack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CarrinhoItem_AspNetUsers_UsuarioId",
                table: "CarrinhoItem");

            migrationBuilder.DropForeignKey(
                name: "FK_CarrinhoItem_ProdutoVariacoes_ProdutoVariacaoId",
                table: "CarrinhoItem");

            migrationBuilder.DropForeignKey(
                name: "FK_CarrinhoItem_Produtos_ProdutoId",
                table: "CarrinhoItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CarrinhoItem",
                table: "CarrinhoItem");

            migrationBuilder.RenameTable(
                name: "CarrinhoItem",
                newName: "CarrinhoItens");

            migrationBuilder.RenameIndex(
                name: "IX_CarrinhoItem_UsuarioId",
                table: "CarrinhoItens",
                newName: "IX_CarrinhoItens_UsuarioId");

            migrationBuilder.RenameIndex(
                name: "IX_CarrinhoItem_ProdutoVariacaoId",
                table: "CarrinhoItens",
                newName: "IX_CarrinhoItens_ProdutoVariacaoId");

            migrationBuilder.RenameIndex(
                name: "IX_CarrinhoItem_ProdutoId",
                table: "CarrinhoItens",
                newName: "IX_CarrinhoItens_ProdutoId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CarrinhoItens",
                table: "CarrinhoItens",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "JogadasBlackjack",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DataJogada = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    Aposta = table.Column<int>(type: "int", nullable: false),
                    Ganhou = table.Column<bool>(type: "bit", nullable: false),
                    PontosGanhos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JogadasBlackjack", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JogadasBlackjack_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JogadasBlackjack_UsuarioId",
                table: "JogadasBlackjack",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_CarrinhoItens_AspNetUsers_UsuarioId",
                table: "CarrinhoItens",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CarrinhoItens_ProdutoVariacoes_ProdutoVariacaoId",
                table: "CarrinhoItens",
                column: "ProdutoVariacaoId",
                principalTable: "ProdutoVariacoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CarrinhoItens_Produtos_ProdutoId",
                table: "CarrinhoItens",
                column: "ProdutoId",
                principalTable: "Produtos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CarrinhoItens_AspNetUsers_UsuarioId",
                table: "CarrinhoItens");

            migrationBuilder.DropForeignKey(
                name: "FK_CarrinhoItens_ProdutoVariacoes_ProdutoVariacaoId",
                table: "CarrinhoItens");

            migrationBuilder.DropForeignKey(
                name: "FK_CarrinhoItens_Produtos_ProdutoId",
                table: "CarrinhoItens");

            migrationBuilder.DropTable(
                name: "JogadasBlackjack");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CarrinhoItens",
                table: "CarrinhoItens");

            migrationBuilder.RenameTable(
                name: "CarrinhoItens",
                newName: "CarrinhoItem");

            migrationBuilder.RenameIndex(
                name: "IX_CarrinhoItens_UsuarioId",
                table: "CarrinhoItem",
                newName: "IX_CarrinhoItem_UsuarioId");

            migrationBuilder.RenameIndex(
                name: "IX_CarrinhoItens_ProdutoVariacaoId",
                table: "CarrinhoItem",
                newName: "IX_CarrinhoItem_ProdutoVariacaoId");

            migrationBuilder.RenameIndex(
                name: "IX_CarrinhoItens_ProdutoId",
                table: "CarrinhoItem",
                newName: "IX_CarrinhoItem_ProdutoId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CarrinhoItem",
                table: "CarrinhoItem",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CarrinhoItem_AspNetUsers_UsuarioId",
                table: "CarrinhoItem",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CarrinhoItem_ProdutoVariacoes_ProdutoVariacaoId",
                table: "CarrinhoItem",
                column: "ProdutoVariacaoId",
                principalTable: "ProdutoVariacoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CarrinhoItem_Produtos_ProdutoId",
                table: "CarrinhoItem",
                column: "ProdutoId",
                principalTable: "Produtos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
