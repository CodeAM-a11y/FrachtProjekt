using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrachtProjekt.Migrations
{
    /// <inheritdoc />
    public partial class FirstMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Flugzeug",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Modell = table.Column<string>(type: "TEXT", nullable: false),
                    Tragkraft = table.Column<uint>(type: "INTEGER", nullable: false),
                    Frachtraum_Volumen = table.Column<uint>(type: "INTEGER", nullable: false),
                    Treibstoff_Kapazität = table.Column<uint>(type: "INTEGER", nullable: false),
                    Treibstoff_Verbrauch = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flugzeug", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Flüge",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Start = table.Column<string>(type: "TEXT", nullable: false),
                    Ziel = table.Column<string>(type: "TEXT", nullable: false),
                    Dauer = table.Column<uint>(type: "INTEGER", nullable: false),
                    FlugzeugId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flüge", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Flüge_Flugzeug_FlugzeugId",
                        column: x => x.FlugzeugId,
                        principalTable: "Flugzeug",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Pilot",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Vorname = table.Column<string>(type: "TEXT", nullable: false),
                    Nachname = table.Column<string>(type: "TEXT", nullable: false),
                    Gerburtsdatum = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Berufserfahrung = table.Column<uint>(type: "INTEGER", nullable: false),
                    FlugzeugId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pilot", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pilot_Flugzeug_FlugzeugId",
                        column: x => x.FlugzeugId,
                        principalTable: "Flugzeug",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Kunde",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Kundenname = table.Column<string>(type: "TEXT", nullable: false),
                    Herstellungs_Ort = table.Column<string>(type: "TEXT", nullable: false),
                    FlügeID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kunde", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kunde_Flüge_FlügeID",
                        column: x => x.FlügeID,
                        principalTable: "Flüge",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Waren",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ware = table.Column<string>(type: "TEXT", nullable: false),
                    Gewicht = table.Column<uint>(type: "INTEGER", nullable: false),
                    KundeId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Waren", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Waren_Kunde_KundeId",
                        column: x => x.KundeId,
                        principalTable: "Kunde",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Fracht",
                columns: table => new
                {
                    Id = table.Column<uint>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Gewicht = table.Column<uint>(type: "INTEGER", nullable: false),
                    Volumen = table.Column<uint>(type: "INTEGER", nullable: false),
                    FlügeId = table.Column<int>(type: "INTEGER", nullable: false),
                    KundeId = table.Column<int>(type: "INTEGER", nullable: true),
                    WarenId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fracht", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fracht_Flüge_FlügeId",
                        column: x => x.FlügeId,
                        principalTable: "Flüge",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Fracht_Kunde_KundeId",
                        column: x => x.KundeId,
                        principalTable: "Kunde",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Fracht_Waren_WarenId",
                        column: x => x.WarenId,
                        principalTable: "Waren",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Flüge_FlugzeugId",
                table: "Flüge",
                column: "FlugzeugId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fracht_FlügeId",
                table: "Fracht",
                column: "FlügeId");

            migrationBuilder.CreateIndex(
                name: "IX_Fracht_KundeId",
                table: "Fracht",
                column: "KundeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fracht_WarenId",
                table: "Fracht",
                column: "WarenId");

            migrationBuilder.CreateIndex(
                name: "IX_Kunde_FlügeID",
                table: "Kunde",
                column: "FlügeID");

            migrationBuilder.CreateIndex(
                name: "IX_Pilot_FlugzeugId",
                table: "Pilot",
                column: "FlugzeugId");

            migrationBuilder.CreateIndex(
                name: "IX_Waren_KundeId",
                table: "Waren",
                column: "KundeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Fracht");

            migrationBuilder.DropTable(
                name: "Pilot");

            migrationBuilder.DropTable(
                name: "Waren");

            migrationBuilder.DropTable(
                name: "Kunde");

            migrationBuilder.DropTable(
                name: "Flüge");

            migrationBuilder.DropTable(
                name: "Flugzeug");
        }
    }
}
