using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace clinica_backend.Migrations
{
    /// <inheritdoc />
    public partial class AddCamposCita_Especialidad_Odontologo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Especialidad",
                table: "Citas",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Odontologo",
                table: "Citas",
                type: "TEXT",
                maxLength: 120,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Especialidad",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "Odontologo",
                table: "Citas");
        }
    }
}
