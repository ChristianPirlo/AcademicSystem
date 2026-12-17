using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademicApi.Migrations
{
    /// <inheritdoc />
    public partial class FixUniqueJadwalKonsultasi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Konsultasi_JadwalKonsultasiId",
                table: "Konsultasi");

            migrationBuilder.CreateIndex(
                name: "IX_Konsultasi_JadwalKonsultasiId",
                table: "Konsultasi",
                column: "JadwalKonsultasiId",
                unique: true,
                filter: "\"StatusKonsultasi\" NOT IN ('Ditolak', 'Dibatalkan')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Konsultasi_JadwalKonsultasiId",
                table: "Konsultasi");

            migrationBuilder.CreateIndex(
                name: "IX_Konsultasi_JadwalKonsultasiId",
                table: "Konsultasi",
                column: "JadwalKonsultasiId",
                unique: true);
        }
    }
}
