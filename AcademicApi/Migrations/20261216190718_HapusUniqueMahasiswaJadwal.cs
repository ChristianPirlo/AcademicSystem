using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademicApi.Migrations
{
    /// <inheritdoc />
    public partial class HapusUniqueMahasiswaJadwal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Konsultasi_MahasiswaId_JadwalKonsultasiId",
                table: "Konsultasi");

            migrationBuilder.CreateIndex(
                name: "IX_Konsultasi_MahasiswaId",
                table: "Konsultasi",
                column: "MahasiswaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Konsultasi_MahasiswaId",
                table: "Konsultasi");

            migrationBuilder.CreateIndex(
                name: "IX_Konsultasi_MahasiswaId_JadwalKonsultasiId",
                table: "Konsultasi",
                columns: new[] { "MahasiswaId", "JadwalKonsultasiId" },
                unique: true);
        }
    }
}
