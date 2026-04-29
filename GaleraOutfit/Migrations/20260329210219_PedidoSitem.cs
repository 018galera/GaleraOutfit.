using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GaleraOutfit.Migrations
{
    /// <inheritdoc />
    public partial class PedidoSitem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bairro",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "Complemento",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "EmailCliente",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "FormaPagamento",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "Numero",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "Cor",
                table: "PedidoItens");

            migrationBuilder.DropColumn(
                name: "NomeProduto",
                table: "PedidoItens");

            migrationBuilder.DropColumn(
                name: "Subtotal",
                table: "PedidoItens");

            migrationBuilder.DropColumn(
                name: "Tamanho",
                table: "PedidoItens");

            migrationBuilder.RenameColumn(
                name: "TelefoneCliente",
                table: "Pedidos",
                newName: "MetodoPagamento");

            migrationBuilder.RenameColumn(
                name: "Rua",
                table: "Pedidos",
                newName: "Endereco");

            migrationBuilder.RenameColumn(
                name: "DataCriacao",
                table: "Pedidos",
                newName: "DataPedido");

            migrationBuilder.AlterColumn<int>(
                name: "ProdutoVariacaoId",
                table: "PedidoItens",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MetodoPagamento",
                table: "Pedidos",
                newName: "TelefoneCliente");

            migrationBuilder.RenameColumn(
                name: "Endereco",
                table: "Pedidos",
                newName: "Rua");

            migrationBuilder.RenameColumn(
                name: "DataPedido",
                table: "Pedidos",
                newName: "DataCriacao");

            migrationBuilder.AddColumn<string>(
                name: "Bairro",
                table: "Pedidos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Complemento",
                table: "Pedidos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailCliente",
                table: "Pedidos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FormaPagamento",
                table: "Pedidos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Numero",
                table: "Pedidos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "ProdutoVariacaoId",
                table: "PedidoItens",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Cor",
                table: "PedidoItens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NomeProduto",
                table: "PedidoItens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Subtotal",
                table: "PedidoItens",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Tamanho",
                table: "PedidoItens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
