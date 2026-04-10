using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Giulipesca.Web.Migrations
{
    /// <inheritdoc />
    public partial class QuitarObservacionDePago : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Observacion",
                table: "Pagos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Observacion",
                table: "Pagos",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
