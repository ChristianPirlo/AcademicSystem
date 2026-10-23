using AcademicApi.Data;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DosenController : ControllerBase
{
    private readonly AcademicDbContext _context;

    public DosenController(AcademicDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Dosen>>> GetAll()
    {
        return await _context.Dosen
            .AsNoTracking()
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Dosen>> GetById(int id)
    {
        var dosen = await _context.Dosen.FindAsync(id);

        if (dosen == null)
            return NotFound(new { message = "Dosen tidak ditemukan." });

        return dosen;
    }

    [HttpPost]
    public async Task<ActionResult<Dosen>> Create(Dosen dosen)
    {
        bool nidnExists = await _context.Dosen
            .AnyAsync(d => d.Nidn == dosen.Nidn);

        if (nidnExists)
            return Conflict(new { message = "NIDN sudah digunakan." });

        _context.Dosen.Add(dosen);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = dosen.DosenId },
            dosen);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Dosen input)
    {
        if (id != input.DosenId)
            return BadRequest(new { message = "ID dosen tidak sesuai." });

        var dosen = await _context.Dosen.FindAsync(id);

        if (dosen == null)
            return NotFound(new { message = "Dosen tidak ditemukan." });

        bool nidnExists = await _context.Dosen
            .AnyAsync(d => d.Nidn == input.Nidn
                        && d.DosenId != id);

        if (nidnExists)
            return Conflict(new { message = "NIDN sudah digunakan." });

        dosen.Nidn = input.Nidn;
        dosen.NamaDosen = input.NamaDosen;
        dosen.Email = input.Email;
        dosen.Prodi = input.Prodi;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var dosen = await _context.Dosen.FindAsync(id);

        if (dosen == null)
            return NotFound(new { message = "Dosen tidak ditemukan." });

        bool hasStudents = await _context.Mahasiswa
            .AnyAsync(m => m.DosenId == id);

        if (hasStudents)
        {
            return Conflict(new
            {
                message = "Dosen tidak dapat dihapus karena masih memiliki mahasiswa."
            });
        }

        _context.Dosen.Remove(dosen);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
