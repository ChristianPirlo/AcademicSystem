using AcademicApi.Data;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JadwalKonsultasiController : ControllerBase
{
    private readonly AcademicDbContext _context;

    public JadwalKonsultasiController(AcademicDbContext context)
    {
        _context = context;
    }

    // GET: api/JadwalKonsultasi
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var jadwal = await _context.JadwalKonsultasi
            .AsNoTracking()
            .Select(j => new
            {
                j.JadwalKonsultasiId,
                j.DosenId,
                NamaDosen = j.Dosen != null
                    ? j.Dosen.NamaDosen : null,
                j.Tanggal,
                j.JamMulai,
                j.JamSelesai,
                j.Metode,
                j.Lokasi,
                j.Keterangan,
                j.StatusJadwal
            })
            .ToListAsync();

        return Ok(jadwal);
    }

    // GET: api/JadwalKonsultasi/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var jadwal = await _context.JadwalKonsultasi
            .AsNoTracking()
            .Where(j => j.JadwalKonsultasiId == id)
            .Select(j => new
            {
                j.JadwalKonsultasiId,
                j.DosenId,
                NamaDosen = j.Dosen != null
                    ? j.Dosen.NamaDosen : null,
                j.Tanggal,
                j.JamMulai,
                j.JamSelesai,
                j.Metode,
                j.Lokasi,
                j.Keterangan,
                j.StatusJadwal
            })
            .FirstOrDefaultAsync();

        if (jadwal == null)
            return NotFound(new
            {
                message = "Jadwal konsultasi tidak ditemukan."
            });

        return Ok(jadwal);
    }

    // GET: api/JadwalKonsultasi/1/tersedia
    [HttpGet("dosen/{dosenId:int}/tersedia")]
    public async Task<IActionResult> GetAvailable(int dosenId)
    {
        var dosenExists = await _context.Dosen
            .AnyAsync(d => d.DosenId == dosenId);

        if (!dosenExists)
            return NotFound(new { message = "Dosen tidak ditemukan." });

        var jadwal = await _context.JadwalKonsultasi
            .AsNoTracking()
            .Where(j => j.DosenId == dosenId
                && j.StatusJadwal == "Tersedia"
                && j.Tanggal >= DateOnly.FromDateTime(DateTime.Today))
            .OrderBy(j => j.Tanggal)
            .ThenBy(j => j.JamMulai)
            .Select(j => new
            {
                j.JadwalKonsultasiId,
                j.DosenId,
                NamaDosen = j.Dosen != null
                    ? j.Dosen.NamaDosen : null,
                j.Tanggal,
                j.JamMulai,
                j.JamSelesai,
                j.Metode,
                j.Lokasi,
                j.Keterangan,
                j.StatusJadwal
            })
            .ToListAsync();

        return Ok(jadwal);
    }

    // POST: api/JadwalKonsultasi
    [HttpPost]
    public async Task<IActionResult> Create(JadwalKonsultasi input)
    {
        if (input.Tanggal < DateOnly.FromDateTime(DateTime.Today))
            return BadRequest(new
            {
                message = "Tanggal jadwal tidak boleh di masa lalu."
            });

        if (input.JamSelesai <= input.JamMulai)
            return BadRequest(new
            {
                message = "Jam selesai harus lebih besar dari jam mulai."
            });

        if (input.Metode != "TatapMuka" && input.Metode != "Online")
            return BadRequest(new
            {
                message = "Metode harus TatapMuka atau Online."
            });

        if (input.Metode == "TatapMuka"
            && string.IsNullOrWhiteSpace(input.Lokasi))
            return BadRequest(new
            {
                message = "Lokasi wajib diisi untuk konsultasi tatap muka."
            });

        var dosenExists = await _context.Dosen
            .AnyAsync(d => d.DosenId == input.DosenId);

        if (!dosenExists)
            return NotFound(new { message = "Dosen tidak ditemukan." });

        input.JadwalKonsultasiId = 0;
        input.Dosen = null;
        input.StatusJadwal = "Tersedia";

        _context.JadwalKonsultasi.Add(input);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = input.JadwalKonsultasiId },
            new
            {
                message = "Jadwal konsultasi berhasil dibuat.",
                input.JadwalKonsultasiId
            });
    }

    // PUT: api/JadwalKonsultasi/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, JadwalKonsultasi input)
    {
        var jadwal = await _context.JadwalKonsultasi
            .FindAsync(id);

        if (jadwal == null)
            return NotFound(new
            {
                message = "Jadwal konsultasi tidak ditemukan."
            });

        if (jadwal.StatusJadwal != "Tersedia")
            return Conflict(new
            {
                message = "Jadwal yang sudah dipesan tidak dapat diubah."
            });

        if (input.Tanggal < DateOnly.FromDateTime(DateTime.Today))
            return BadRequest(new
            {
                message = "Tanggal jadwal tidak boleh di masa lalu."
            });

        if (input.JamSelesai <= input.JamMulai)
            return BadRequest(new
            {
                message = "Jam selesai harus lebih besar dari jam mulai."
            });

        if (input.Metode != "TatapMuka" && input.Metode != "Online")
            return BadRequest(new
            {
                message = "Metode harus TatapMuka atau Online."
            });

        if (input.Metode == "TatapMuka"
            && string.IsNullOrWhiteSpace(input.Lokasi))
            return BadRequest(new
            {
                message = "Lokasi wajib diisi untuk konsultasi tatap muka."
            });

        var dosenExists = await _context.Dosen
            .AnyAsync(d => d.DosenId == input.DosenId);

        if (!dosenExists)
            return NotFound(new { message = "Dosen tidak ditemukan." });

        jadwal.DosenId = input.DosenId;
        jadwal.Tanggal = input.Tanggal;
        jadwal.JamMulai = input.JamMulai;
        jadwal.JamSelesai = input.JamSelesai;
        jadwal.Metode = input.Metode;
        jadwal.Lokasi = input.Lokasi;
        jadwal.Keterangan = input.Keterangan;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/JadwalKonsultasi/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var jadwal = await _context.JadwalKonsultasi
            .FindAsync(id);

        if (jadwal == null)
            return NotFound(new
            {
                message = "Jadwal konsultasi tidak ditemukan."
            });

        bool hasConsultation = await _context.Konsultasi
            .AnyAsync(k => k.JadwalKonsultasiId == id);

        if (hasConsultation)
            return Conflict(new
            {
                message = "Jadwal tidak dapat dihapus karena sudah digunakan."
            });

        _context.JadwalKonsultasi.Remove(jadwal);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
