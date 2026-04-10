using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Giulipesca.Web.Migrations
{
    /// <inheritdoc />
    public partial class AgregarNombrePacienteAPedido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NombrePaciente",
                table: "Pedidos",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombrePaciente",
                table: "Pedidos");
        }
    }
}
