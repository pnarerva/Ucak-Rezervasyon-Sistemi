using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Uçak_Rezervasyon_Sistemi.Migrations
{
    /// <inheritdoc />
    public partial class KuponTablosu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kuponlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Kod = table.Column<string>(type: "TEXT", nullable: false),
                    YuzdeIndirim = table.Column<decimal>(type: "TEXT", nullable: false),
                    TutarIndirim = table.Column<decimal>(type: "TEXT", nullable: false),
                    SonKullanmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AktifMi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kuponlar", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kuponlar");
        }
    }
}
