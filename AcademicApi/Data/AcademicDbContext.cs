using AcademicApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Data;

public class AcademicDbContext : DbContext
{
    public AcademicDbContext(
        DbContextOptions<AcademicDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dosen> Dosen => Set<Dosen>();

    public DbSet<Mahasiswa> Mahasiswa => Set<Mahasiswa>();

    public DbSet<JadwalKonsultasi> JadwalKonsultasi =>
        Set<JadwalKonsultasi>();

    public DbSet<Konsultasi> Konsultasi =>
        Set<Konsultasi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique NIDN dosen
        modelBuilder.Entity<Dosen>()
            .HasIndex(d => d.Nidn)
            .IsUnique();

        // Unique NIM mahasiswa
        modelBuilder.Entity<Mahasiswa>()
            .HasIndex(m => m.Nim)
            .IsUnique();

        // Relasi dosen dan mahasiswa
        modelBuilder.Entity<Dosen>()
            .HasMany(d => d.Mahasiswa)
            .WithOne(m => m.Dosen)
            .HasForeignKey(m => m.DosenId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Relasi dosen dan jadwal konsultasi
        modelBuilder.Entity<JadwalKonsultasi>()
            .HasOne(j => j.Dosen)
            .WithMany()
            .HasForeignKey(j => j.DosenId)
            .OnDelete(DeleteBehavior.Restrict);

        // Satu jadwal hanya boleh memiliki satu konsultasi aktif.
        // Jadwal dapat digunakan kembali setelah ditolak atau dibatalkan.
        modelBuilder.Entity<Konsultasi>()
            .HasIndex(k => k.JadwalKonsultasiId)
            .IsUnique()
            .HasFilter("\"StatusKonsultasi\" NOT IN ('Ditolak', 'Dibatalkan')");

        // Relasi konsultasi dan jadwal
        modelBuilder.Entity<Konsultasi>()
            .HasOne(k => k.JadwalKonsultasi)
            .WithMany()
            .HasForeignKey(k => k.JadwalKonsultasiId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relasi konsultasi dan mahasiswa
        modelBuilder.Entity<Konsultasi>()
            .HasOne(k => k.Mahasiswa)
            .WithMany()
            .HasForeignKey(k => k.MahasiswaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
