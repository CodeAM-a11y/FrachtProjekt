using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrachtProjekt.Migrations
{
    /// <inheritdoc />
    public partial class FlugzeugModelAngepasst : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Flüge_FlugzeugId",
                table: "Flüge");

            migrationBuilder.CreateIndex(
                name: "IX_Flüge_FlugzeugId",
                table: "Flüge",
                column: "FlugzeugId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Flüge_FlugzeugId",
                table: "Flüge");

            migrationBuilder.CreateIndex(
                name: "IX_Flüge_FlugzeugId",
                table: "Flüge",
                column: "FlugzeugId",
                unique: true);
        }
    }
}
