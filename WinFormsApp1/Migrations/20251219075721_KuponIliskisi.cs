using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Uçak_Rezervasyon_Sistemi.Migrations
{
    /// <inheritdoc />
    public partial class KuponIliskisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KuponId",
                table: "Rezervasyonlar",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rezervasyonlar_KuponId",
                table: "Rezervasyonlar",
                column: "KuponId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rezervasyonlar_Kuponlar_KuponId",
                table: "Rezervasyonlar",
                column: "KuponId",
                principalTable: "Kuponlar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rezervasyonlar_Kuponlar_KuponId",
                table: "Rezervasyonlar");

            migrationBuilder.DropIndex(
                name: "IX_Rezervasyonlar_KuponId",
                table: "Rezervasyonlar");

            migrationBuilder.DropColumn(
                name: "KuponId",
                table: "Rezervasyonlar");
        }
    }
}
