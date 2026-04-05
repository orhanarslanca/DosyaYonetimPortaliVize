using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DosyaYonetimPortali.API.Migrations
{
    /// <inheritdoc />
    public partial class CascadeKategori : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dosyalar_Kategoriler_KategoriId",
                table: "Dosyalar");

            migrationBuilder.AddForeignKey(
                name: "FK_Dosyalar_Kategoriler_KategoriId",
                table: "Dosyalar",
                column: "KategoriId",
                principalTable: "Kategoriler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dosyalar_Kategoriler_KategoriId",
                table: "Dosyalar");

            migrationBuilder.AddForeignKey(
                name: "FK_Dosyalar_Kategoriler_KategoriId",
                table: "Dosyalar",
                column: "KategoriId",
                principalTable: "Kategoriler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
