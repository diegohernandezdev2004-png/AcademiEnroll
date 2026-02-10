using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademiEnroll.Migrations
{
    /// <inheritdoc />
    public partial class AddFacultadAndRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdFacultad",
                table: "Carreras",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Facultades",
                columns: table => new
                {
                    IdFacultad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facultades", x => x.IdFacultad);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Carreras_IdFacultad",
                table: "Carreras",
                column: "IdFacultad");

            migrationBuilder.AddForeignKey(
                name: "FK_Carreras_Facultades_IdFacultad",
                table: "Carreras",
                column: "IdFacultad",
                principalTable: "Facultades",
                principalColumn: "IdFacultad",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carreras_Facultades_IdFacultad",
                table: "Carreras");

            migrationBuilder.DropTable(
                name: "Facultades");

            migrationBuilder.DropIndex(
                name: "IX_Carreras_IdFacultad",
                table: "Carreras");

            migrationBuilder.DropColumn(
                name: "IdFacultad",
                table: "Carreras");
        }
    }
}
