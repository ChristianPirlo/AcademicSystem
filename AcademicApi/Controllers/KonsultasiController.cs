using AcademicApi.Data;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KonsultasiController : ControllerBase
{
    private readonly AcademicDbContext _context;

    public KonsultasiController(AcademicDbContext context)
    {
        _context = context;
    }

    // GET: api/Konsultasi/mahasiswa/1
    [HttpGet("mahasiswa/{mahasiswaId:int}")]
    public async Task<IActionResult> GetByMahasiswa(int mahasiswaId)
    {
        var data = await _context.Konsultasi
            .AsNoTracking()
            .Where(k => k.MahasiswaId == mahasiswaId)
            .Select(k => new
            {
                k.KonsultasiId,
                k.MahasiswaId,
                NamaMahasiswa = k.Mahasiswa!.NamaMahasiswa,
                k.JadwalKonsultasiId,
                k.Topik,
                k.Deskripsi,
                k.TanggalPengajuan,
                k.StatusKonsultasi,
                k.AlasanPenolakan,
                k.CatatanDosen,
                k.WaktuCheckIn,
                k.LatitudeCheckIn,
                k.LongitudeCheckIn,
                k.AkurasiLokasi,
                k.JadwalKonsultasi!.Tanggal,
                k.JadwalKonsultasi.JamMulai,
                k.JadwalKonsultasi.JamSelesai,
                k.JadwalKonsultasi.Metode,
                k.JadwalKonsultasi.Lokasi,
                k.JadwalKonsultasi.DosenId
            })
            .ToListAsync();

        return Ok(data);
    }

    // GET: api/Konsultasi/dosen/1
    [HttpGet("dosen/{dosenId:int}")]
    public async Task<IActionResult> GetByDosen(int dosenId)
    {
        var data = await _context.Konsultasi
            .AsNoTracking()
            .Where(k => k.JadwalKonsultasi!.DosenId == dosenId)
            .Select(k => new
            {
                k.KonsultasiId,
                k.MahasiswaId,
                NamaMahasiswa = k.Mahasiswa!.NamaMahasiswa,
                Nim = k.Mahasiswa.Nim,
                k.JadwalKonsultasiId,
                k.Topik,
                k.Deskripsi,
                k.TanggalPengajuan,
                k.StatusKonsultasi,
                k.AlasanPenolakan,
                k.CatatanDosen,
                k.WaktuCheckIn,
                k.LatitudeCheckIn,
                k.LongitudeCheckIn,
                k.AkurasiLokasi,
                k.JadwalKonsultasi!.Tanggal,
                k.JadwalKonsultasi.JamMulai,
                k.JadwalKonsultasi.JamSelesai,
                k.JadwalKonsultasi.Metode,
                k.JadwalKonsultasi.Lokasi
            })
            .ToListAsync();

        return Ok(data);
    }

    // GET: api/Konsultasi/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _context.Konsultasi
            .AsNoTracking()
            .Where(k => k.KonsultasiId == id)
            .Select(k => new
            {
                k.KonsultasiId,
                k.MahasiswaId,
                NamaMahasiswa = k.Mahasiswa!.NamaMahasiswa,
                k.JadwalKonsultasiId,
                k.Topik,
                k.Deskripsi,
                k.TanggalPengajuan,
                k.StatusKonsultasi,
                k.AlasanPenolakan,
                k.CatatanDosen,
                k.WaktuCheckIn,
                k.LatitudeCheckIn,
                k.LongitudeCheckIn,
                k.AkurasiLokasi,
                k.JadwalKonsultasi!.Tanggal,
                k.JadwalKonsultasi.JamMulai,
                k.JadwalKonsultasi.JamSelesai,
                k.JadwalKonsultasi.Metode,
                k.JadwalKonsultasi.Lokasi,
                k.JadwalKonsultasi.DosenId
            })
            .FirstOrDefaultAsync();

        if (data == null)
            return NotFound(new { message = "Konsultasi tidak ditemukan." });

        return Ok(data);
    }

    // POST: api/Konsultasi
    [HttpPost]
    public async Task<IActionResult> Create(Konsultasi input)
    {
        var mahasiswa = await _context.Mahasiswa
            .FirstOrDefaultAsync(m => m.MahasiswaId == input.MahasiswaId);

        if (mahasiswa == null)
            return NotFound(new { message = "Mahasiswa tidak ditemukan." });

        var jadwal = await _context.JadwalKonsultasi
            .FirstOrDefaultAsync(j =>
                j.JadwalKonsultasiId == input.JadwalKonsultasiId);

        if (jadwal == null)
            return NotFound(new { message = "Jadwal tidak ditemukan." });

        // Memastikan jadwal berasal dari dosen wali mahasiswa
        if (jadwal.DosenId != mahasiswa.DosenId)
        {
            return BadRequest(new
            {
                message = "Jadwal harus berasal dari dosen wali mahasiswa."
            });
        }

        // Memastikan jadwal masih tersedia
        if (jadwal.StatusJadwal != "Tersedia")
        {
            return Conflict(new
            {
                message = "Jadwal sudah tidak tersedia."
            });
        }

        // Memastikan tanggal jadwal tidak lewat
        if (jadwal.Tanggal < DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new
            {
                message = "Tanggal jadwal sudah lewat."
            });
        }

        // Validasi topik
        if (string.IsNullOrWhiteSpace(input.Topik)
            || input.Topik.Length > 150)
        {
            return BadRequest(new
            {
                message = "Topik wajib diisi maksimal 150 karakter."
            });
        }

        // Validasi deskripsi
        if (string.IsNullOrWhiteSpace(input.Deskripsi)
            || input.Deskripsi.Length > 1000)
        {
            return BadRequest(new
            {
                message = "Deskripsi wajib diisi maksimal 1000 karakter."
            });
        }

        // Hanya menghitung konsultasi yang masih aktif
        bool alreadyBooked = await _context.Konsultasi
            .AnyAsync(k =>
                k.JadwalKonsultasiId == jadwal.JadwalKonsultasiId
                && k.StatusKonsultasi != "Ditolak"
                && k.StatusKonsultasi != "Dibatalkan");

        if (alreadyBooked)
        {
            return Conflict(new
            {
                message = "Jadwal sudah dipesan mahasiswa lain."
            });
        }

        // Mengatur data konsultasi dari server
        input.KonsultasiId = 0;
        input.TanggalPengajuan = DateTime.UtcNow;
        input.StatusKonsultasi = "Diajukan";
        input.AlasanPenolakan = null;
        input.CatatanDosen = null;
        input.WaktuCheckIn = null;
        input.LatitudeCheckIn = null;
        input.LongitudeCheckIn = null;
        input.AkurasiLokasi = null;
        input.Mahasiswa = null;
        input.JadwalKonsultasi = null;

        // Mengubah status jadwal menjadi dipesan
        jadwal.StatusJadwal = "Dipesan";

        _context.Konsultasi.Add(input);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "Jadwal sudah dipesan oleh mahasiswa lain."
            });
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = input.KonsultasiId },
            new
            {
                message = "Pengajuan konsultasi berhasil.",
                input.KonsultasiId
            });
    }

    // PUT: api/Konsultasi/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Konsultasi input)
    {
        var konsultasi = await _context.Konsultasi.FindAsync(id);

        if (konsultasi == null)
            return NotFound(new { message = "Konsultasi tidak ditemukan." });

        if (konsultasi.StatusKonsultasi != "Diajukan")
        {
            return Conflict(new
            {
                message = "Topik dan deskripsi hanya dapat diubah sebelum disetujui."
            });
        }

        if (string.IsNullOrWhiteSpace(input.Topik)
            || input.Topik.Length > 150)
        {
            return BadRequest(new
            {
                message = "Topik wajib diisi maksimal 150 karakter."
            });
        }

        if (string.IsNullOrWhiteSpace(input.Deskripsi)
            || input.Deskripsi.Length > 1000)
        {
            return BadRequest(new
            {
                message = "Deskripsi wajib diisi maksimal 1000 karakter."
            });
        }

        konsultasi.Topik = input.Topik;
        konsultasi.Deskripsi = input.Deskripsi;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // PUT: api/Konsultasi/1/setujui
    [HttpPut("{id:int}/setujui")]
    public async Task<IActionResult> Approve(int id)
    {
        var konsultasi = await _context.Konsultasi
            .Include(k => k.JadwalKonsultasi)
            .FirstOrDefaultAsync(k => k.KonsultasiId == id);

        if (konsultasi == null)
            return NotFound(new { message = "Konsultasi tidak ditemukan." });

        if (konsultasi.StatusKonsultasi != "Diajukan")
        {
            return Conflict(new
            {
                message = "Status konsultasi tidak dapat disetujui."
            });
        }

        konsultasi.StatusKonsultasi = "Disetujui";

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Konsultasi berhasil disetujui."
        });
    }

    // PUT: api/Konsultasi/1/tolak
    [HttpPut("{id:int}/tolak")]
    public async Task<IActionResult> Reject(
        int id,
        [FromBody] PenolakanRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Alasan)
            || request.Alasan.Length > 500)
        {
            return BadRequest(new
            {
                message = "Alasan penolakan wajib diisi maksimal 500 karakter."
            });
        }

        var konsultasi = await _context.Konsultasi
            .Include(k => k.JadwalKonsultasi)
            .FirstOrDefaultAsync(k => k.KonsultasiId == id);

        if (konsultasi == null)
            return NotFound(new { message = "Konsultasi tidak ditemukan." });

        if (konsultasi.StatusKonsultasi != "Diajukan")
        {
            return Conflict(new
            {
                message = "Konsultasi tidak dapat ditolak."
            });
        }

        konsultasi.StatusKonsultasi = "Ditolak";
        konsultasi.AlasanPenolakan = request.Alasan;

        if (konsultasi.JadwalKonsultasi != null)
        {
            konsultasi.JadwalKonsultasi.StatusJadwal = "Tersedia";
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Konsultasi berhasil ditolak."
        });
    }

    // PUT: api/Konsultasi/1/selesaikan
    [HttpPut("{id:int}/selesaikan")]
    public async Task<IActionResult> Complete(
        int id,
        [FromBody] CatatanRequest request)
    {
        var konsultasi = await _context.Konsultasi
            .Include(k => k.JadwalKonsultasi)
            .FirstOrDefaultAsync(k => k.KonsultasiId == id);

        if (konsultasi == null)
            return NotFound(new { message = "Konsultasi tidak ditemukan." });

        if (konsultasi.StatusKonsultasi != "Disetujui")
        {
            return Conflict(new
            {
                message = "Hanya konsultasi yang disetujui dapat diselesaikan."
            });
        }

        konsultasi.StatusKonsultasi = "Selesai";
        konsultasi.CatatanDosen = request.Catatan;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Konsultasi berhasil diselesaikan."
        });
    }

    // PUT: api/Konsultasi/1/batalkan
    [HttpPut("{id:int}/batalkan")]
    public async Task<IActionResult> Cancel(int id)
    {
        var konsultasi = await _context.Konsultasi
            .Include(k => k.JadwalKonsultasi)
            .FirstOrDefaultAsync(k => k.KonsultasiId == id);

        if (konsultasi == null)
            return NotFound(new { message = "Konsultasi tidak ditemukan." });

        if (konsultasi.StatusKonsultasi != "Diajukan"
            && konsultasi.StatusKonsultasi != "Disetujui")
        {
            return Conflict(new
            {
                message = "Konsultasi tidak dapat dibatalkan."
            });
        }

        konsultasi.StatusKonsultasi = "Dibatalkan";

        if (konsultasi.JadwalKonsultasi != null)
        {
            konsultasi.JadwalKonsultasi.StatusJadwal = "Tersedia";
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Konsultasi berhasil dibatalkan."
        });
    }

    // POST: api/Konsultasi/1/check-in
    [HttpPost("{id:int}/check-in")]
    public async Task<IActionResult> CheckIn(
        int id,
        [FromBody] CheckInRequest request)
    {
        var konsultasi = await _context.Konsultasi
            .Include(k => k.JadwalKonsultasi)
            .FirstOrDefaultAsync(k => k.KonsultasiId == id);

        if (konsultasi == null)
            return NotFound(new { message = "Konsultasi tidak ditemukan." });

        var jadwal = konsultasi.JadwalKonsultasi;

        if (jadwal == null)
        {
            return BadRequest(new
            {
                message = "Jadwal konsultasi tidak ditemukan."
            });
        }

        if (konsultasi.StatusKonsultasi != "Disetujui")
        {
            return Conflict(new
            {
                message = "Konsultasi belum disetujui."
            });
        }

        if (jadwal.Metode != "TatapMuka")
        {
            return BadRequest(new
            {
                message = "Check-in hanya untuk konsultasi tatap muka."
            });
        }

        if (konsultasi.WaktuCheckIn != null)
        {
            return Conflict(new
            {
                message = "Check-in sudah dilakukan."
            });
        }

        if (jadwal.Tanggal != DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new
            {
                message = "Check-in hanya dapat dilakukan pada tanggal konsultasi."
            });
        }

        var now = DateTime.Now;
        var start = now.Date.Add(jadwal.JamMulai.ToTimeSpan());

        if (now < start.AddMinutes(-30)
            || now > start.AddMinutes(60))
        {
            return BadRequest(new
            {
                message = "Check-in hanya dapat dilakukan 30 menit sebelum hingga 60 menit setelah jadwal dimulai."
            });
        }

        if (request.Latitude < -90 || request.Latitude > 90
            || request.Longitude < -180 || request.Longitude > 180
            || request.Akurasi <= 0)
        {
            return BadRequest(new
            {
                message = "Koordinat atau akurasi lokasi tidak valid."
            });
        }

        konsultasi.WaktuCheckIn = DateTime.UtcNow;
        konsultasi.LatitudeCheckIn = request.Latitude;
        konsultasi.LongitudeCheckIn = request.Longitude;
        konsultasi.AkurasiLokasi = request.Akurasi;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Check-in berhasil."
        });
    }
}

// Request untuk penolakan konsultasi
public class PenolakanRequest
{
    public string Alasan { get; set; } = string.Empty;
}

// Request untuk catatan dosen
public class CatatanRequest
{
    public string? Catatan { get; set; }
}

// Request untuk geolocation check-in
public class CheckInRequest
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double Akurasi { get; set; }
}
