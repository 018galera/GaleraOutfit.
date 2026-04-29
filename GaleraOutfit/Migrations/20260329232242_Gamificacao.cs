using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GaleraOutfit.Migrations
{
    /// <inheritdoc />
    public partial class Gamificacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CustoPontos",
                table: "Recompensas",
                newName: "PontosNecessarios");

            migrationBuilder.RenameColumn(
                name: "Ativa",
                table: "Recompensas",
                newName: "Ativo");

            migrationBuilder.AddColumn<string>(
                name: "ImagemUrl",
                table: "Recompensas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ResgatesRecompensas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RecompensaId = table.Column<int>(type: "int", nullable: false),
                    PontosUtilizados = table.Column<int>(type: "int", nullable: false),
                    DataResgate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResgatesRecompensas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResgatesRecompensas_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ResgatesRecompensas_Recompensas_RecompensaId",
                        column: x => x.RecompensaId,
                        principalTable: "Recompensas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ResgatesRecompensas_RecompensaId",
                table: "ResgatesRecompensas",
                column: "RecompensaId");

            migrationBuilder.CreateIndex(
                name: "IX_ResgatesRecompensas_UsuarioId",
                table: "ResgatesRecompensas",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResgatesRecompensas");

            migrationBuilder.DropColumn(
                name: "ImagemUrl",
                table: "Recompensas");

            migrationBuilder.RenameColumn(
                name: "PontosNecessarios",
                table: "Recompensas",
                newName: "CustoPontos");

            migrationBuilder.RenameColumn(
                name: "Ativo",
                table: "Recompensas",
                newName: "Ativa");
        }
    }
}
