using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademicApi.Models
{
    public class JadwalKonsultasi
    {
        [Key]
        public int JadwalKonsultasiId { get; set; }

        [Required]
        public int DosenId { get; set; }

        [Required]
        public DateOnly Tanggal { get; set; }

        [Required]
        public TimeOnly JamMulai { get; set; }

        [Required]
        public TimeOnly JamSelesai { get; set; }

        [Required]
        [MaxLength(20)]
        public string Metode { get; set; } = "TatapMuka";

        [MaxLength(200)]
        public string? Lokasi { get; set; }

        [MaxLength(300)]
        public string? Keterangan { get; set; }

        [Required]
        [MaxLength(20)]
        public string StatusJadwal { get; set; } = "Tersedia";

        [ForeignKey(nameof(DosenId))]
        public Dosen? Dosen { get; set; }
    }
}
