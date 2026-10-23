using AcademicApi.Data;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MahasiswaController : ControllerBase
{
    private readonly AcademicDbContext _context;

    public MahasiswaController(AcademicDbContext context)
    {
        _context = context;
    }

    // GET: api/mahasiswa
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var mahasiswa = await _context.Mahasiswa
            .AsNoTracking()
            .Select(m => new
            {
                m.MahasiswaId,
                m.Nim,
                m.NamaMahasiswa,
                m.Email,
                m.Angkatan,
                m.DosenId,
                NamaDosenWali = m.Dosen != null
                    ? m.Dosen.NamaDosen
                    : null
            })
            .ToListAsync();

        return Ok(mahasiswa);
    }

    // GET: api/mahasiswa/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var mahasiswa = await _context.Mahasiswa
            .AsNoTracking()
            .Where(m => m.MahasiswaId == id)
            .Select(m => new
            {
                m.MahasiswaId,
                m.Nim,
                m.NamaMahasiswa,
                m.Email,
                m.Angkatan,
                m.DosenId,
                NamaDosenWali = m.Dosen != null
                    ? m.Dosen.NamaDosen
                    : null
            })
            .FirstOrDefaultAsync();

        if (mahasiswa == null)
            return NotFound(new { message = "Mahasiswa tidak ditemukan." });

        return Ok(mahasiswa);
    }

    // POST: api/mahasiswa
    [HttpPost]
    public async Task<IActionResult> Create(Mahasiswa mahasiswa)
    {
        bool nimExists = await _context.Mahasiswa
            .AnyAsync(m => m.Nim == mahasiswa.Nim);

        if (nimExists)
            return Conflict(new { message = "NIM sudah digunakan." });

        bool dosenExists = await _context.Dosen
            .AnyAsync(d => d.DosenId == mahasiswa.DosenId);

        if (!dosenExists)
            return BadRequest(new { message = "Dosen wali tidak ditemukan." });

        _context.Mahasiswa.Add(mahasiswa);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = mahasiswa.MahasiswaId },
            new
            {
                mahasiswa.MahasiswaId,
                mahasiswa.Nim,
                mahasiswa.NamaMahasiswa,
                mahasiswa.Email,
                mahasiswa.Angkatan,
                mahasiswa.DosenId
            });
    }

    // PUT: api/mahasiswa/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Mahasiswa input)
    {
        if (id != input.MahasiswaId)
            return BadRequest(new { message = "ID mahasiswa tidak sesuai." });

        var mahasiswa = await _context.Mahasiswa.FindAsync(id);

        if (mahasiswa == null)
            return NotFound(new { message = "Mahasiswa tidak ditemukan." });

        bool nimExists = await _context.Mahasiswa
            .AnyAsync(m => m.Nim == input.Nim
                        && m.MahasiswaId != id);

        if (nimExists)
            return Conflict(new { message = "NIM sudah digunakan." });

        bool dosenExists = await _context.Dosen
            .AnyAsync(d => d.DosenId == input.DosenId);

        if (!dosenExists)
            return BadRequest(new { message = "Dosen wali tidak ditemukan." });

        mahasiswa.Nim = input.Nim;
        mahasiswa.NamaMahasiswa = input.NamaMahasiswa;
        mahasiswa.Email = input.Email;
        mahasiswa.Angkatan = input.Angkatan;
        mahasiswa.DosenId = input.DosenId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/mahasiswa/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var mahasiswa = await _context.Mahasiswa.FindAsync(id);

        if (mahasiswa == null)
            return NotFound(new { message = "Mahasiswa tidak ditemukan." });

        _context.Mahasiswa.Remove(mahasiswa);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
