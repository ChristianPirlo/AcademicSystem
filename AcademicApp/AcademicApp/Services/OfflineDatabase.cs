using AcademicApp.Shared.Services;
using SQLite;
using System.IO;
using System.Linq;

namespace AcademicApp.Services;

public class OfflineDatabase : IOfflineDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public OfflineDatabase()
    {
        string path = Path.Combine(
            FileSystem.AppDataDirectory,
            "academic_offline.db3"
        );

        _database = new SQLiteAsyncConnection(path);
    }

    // =====================================
    // MEMBUAT TABEL SQLITE
    // =====================================

    private async Task PastikanTabelAsync()
    {
        await _database.CreateTableAsync<OfflineKonsultasiDb>();
        await _database.CreateTableAsync<OfflineMahasiswaDb>();
        await _database.CreateTableAsync<OfflineDraftDb>();
        await _database.CreateTableAsync<OfflineJadwalDb>();
    }

    // =====================================
    // PENYIMPANAN RIWAYAT KONSULTASI
    // =====================================

    public async Task SimpanRiwayatAsync(OfflineKonsultasi data)
    {
        await PastikanTabelAsync();

        var item = new OfflineKonsultasiDb
        {
            KonsultasiId = data.KonsultasiId,
            MahasiswaId = data.MahasiswaId,
            Topik = data.Topik,
            Deskripsi = data.Deskripsi,
            Tanggal = data.Tanggal,
            JamMulai = data.JamMulai,
            JamSelesai = data.JamSelesai,
            Metode = data.Metode,
            Lokasi = data.Lokasi,
            StatusKonsultasi = data.StatusKonsultasi,
            WaktuCheckIn = data.WaktuCheckIn
        };

        await _database.InsertOrReplaceAsync(item);
    }

    public async Task<List<OfflineKonsultasi>> AmbilRiwayatAsync(
        int mahasiswaId)
    {
        await PastikanTabelAsync();

        var data = await _database.Table<OfflineKonsultasiDb>()
            .Where(x => x.MahasiswaId == mahasiswaId)
            .ToListAsync();

        return data.Select(x => new OfflineKonsultasi
        {
            KonsultasiId = x.KonsultasiId,
            MahasiswaId = x.MahasiswaId,
            Topik = x.Topik,
            Deskripsi = x.Deskripsi,
            Tanggal = x.Tanggal,
            JamMulai = x.JamMulai,
            JamSelesai = x.JamSelesai,
            Metode = x.Metode,
            Lokasi = x.Lokasi,
            StatusKonsultasi = x.StatusKonsultasi,
            WaktuCheckIn = x.WaktuCheckIn
        }).ToList();
    }

    // =====================================
    // PENYIMPANAN DATA MAHASISWA
    // =====================================

    public async Task SimpanMahasiswaAsync(OfflineMahasiswa data)
    {
        await PastikanTabelAsync();

        var item = new OfflineMahasiswaDb
        {
            MahasiswaId = data.MahasiswaId,
            Nim = data.Nim,
            NamaMahasiswa = data.NamaMahasiswa,
            Email = data.Email,
            Angkatan = data.Angkatan,
            DosenId = data.DosenId,
            NamaDosenWali = data.NamaDosenWali
        };

        await _database.InsertOrReplaceAsync(item);
    }

    public async Task<List<OfflineMahasiswa>> AmbilMahasiswaAsync()
    {
        await PastikanTabelAsync();

        var data = await _database.Table<OfflineMahasiswaDb>()
            .ToListAsync();

        return data.Select(x => new OfflineMahasiswa
        {
            MahasiswaId = x.MahasiswaId,
            Nim = x.Nim,
            NamaMahasiswa = x.NamaMahasiswa,
            Email = x.Email,
            Angkatan = x.Angkatan,
            DosenId = x.DosenId,
            NamaDosenWali = x.NamaDosenWali
        }).ToList();
    }

    // =====================================
    // PENYIMPANAN DRAFT KONSULTASI OFFLINE
    // =====================================

    public async Task SimpanDraftAsync(OfflineDraft data)
    {
        await PastikanTabelAsync();

        var draft = new OfflineDraftDb
        {
            MahasiswaId = data.MahasiswaId,
            JadwalKonsultasiId = data.JadwalKonsultasiId,
            Topik = data.Topik,
            Deskripsi = data.Deskripsi,
            TanggalDisimpan = data.TanggalDisimpan
        };

        await _database.InsertAsync(draft);
    }

    // =====================================
    // MENGAMBIL DRAFT KONSULTASI OFFLINE
    // =====================================

    public async Task<List<OfflineDraft>> AmbilDraftAsync(int mahasiswaId)
    {
        await PastikanTabelAsync();

        var data = await _database.Table<OfflineDraftDb>()
            .Where(x => x.MahasiswaId == mahasiswaId)
            .ToListAsync();

        return data.Select(x => new OfflineDraft
        {
            DraftId = x.DraftId,
            MahasiswaId = x.MahasiswaId,
            JadwalKonsultasiId = x.JadwalKonsultasiId,
            Topik = x.Topik,
            Deskripsi = x.Deskripsi,
            TanggalDisimpan = x.TanggalDisimpan
        }).ToList();
    }

    // =====================================
    // MENGHAPUS DRAFT SETELAH BERHASIL SYNC
    // =====================================

    public async Task HapusDraftAsync(int draftId)
    {
        await PastikanTabelAsync();

        await _database.DeleteAsync<OfflineDraftDb>(draftId);
    }

    // =====================================
    // MENYIMPAN JADWAL KONSULTASI OFFLINE
    // =====================================

    public async Task SimpanJadwalAsync(OfflineJadwal data)
    {
        await PastikanTabelAsync();

        var item = new OfflineJadwalDb
        {
            JadwalKonsultasiId = data.JadwalKonsultasiId,
            DosenId = data.DosenId,
            NamaDosen = data.NamaDosen,
            Tanggal = data.Tanggal,
            JamMulai = data.JamMulai,
            JamSelesai = data.JamSelesai,
            Metode = data.Metode,
            Lokasi = data.Lokasi,
            Keterangan = data.Keterangan,
            StatusJadwal = data.StatusJadwal
        };

        await _database.InsertOrReplaceAsync(item);
    }

    // =====================================
    // MENGAMBIL JADWAL KONSULTASI OFFLINE
    // =====================================

    public async Task<List<OfflineJadwal>> AmbilJadwalAsync(int dosenId)
    {
        await PastikanTabelAsync();

        var data = await _database.Table<OfflineJadwalDb>()
            .Where(x => x.DosenId == dosenId)
            .ToListAsync();

        return data.Select(x => new OfflineJadwal
        {
            JadwalKonsultasiId = x.JadwalKonsultasiId,
            DosenId = x.DosenId,
            NamaDosen = x.NamaDosen,
            Tanggal = x.Tanggal,
            JamMulai = x.JamMulai,
            JamSelesai = x.JamSelesai,
            Metode = x.Metode,
            Lokasi = x.Lokasi,
            Keterangan = x.Keterangan,
            StatusJadwal = x.StatusJadwal
        }).ToList();
    }

    // =====================================
    // MODEL TABEL RIWAYAT
    // =====================================

    private class OfflineKonsultasiDb
    {
        [PrimaryKey]
        public int KonsultasiId { get; set; }

        public int MahasiswaId { get; set; }
        public string Topik { get; set; } = "";
        public string Deskripsi { get; set; } = "";
        public string Tanggal { get; set; } = "";
        public string JamMulai { get; set; } = "";
        public string JamSelesai { get; set; } = "";
        public string Metode { get; set; } = "";
        public string Lokasi { get; set; } = "";
        public string StatusKonsultasi { get; set; } = "";
        public string WaktuCheckIn { get; set; } = "";
    }

    // =====================================
    // MODEL TABEL MAHASISWA
    // =====================================

    private class OfflineMahasiswaDb
    {
        [PrimaryKey]
        public int MahasiswaId { get; set; }

        public string Nim { get; set; } = "";
        public string NamaMahasiswa { get; set; } = "";
        public string Email { get; set; } = "";
        public int Angkatan { get; set; }
        public int DosenId { get; set; }
        public string NamaDosenWali { get; set; } = "";
    }

    // =====================================
    // MODEL TABEL DRAFT
    // =====================================

    private class OfflineDraftDb
    {
        [PrimaryKey, AutoIncrement]
        public int DraftId { get; set; }

        public int MahasiswaId { get; set; }
        public int JadwalKonsultasiId { get; set; }
        public string Topik { get; set; } = "";
        public string Deskripsi { get; set; } = "";
        public string TanggalDisimpan { get; set; } = "";
    }

    // =====================================
    // MODEL TABEL JADWAL OFFLINE
    // =====================================

    private class OfflineJadwalDb
    {
        [PrimaryKey]
        public int JadwalKonsultasiId { get; set; }

        public int DosenId { get; set; }
        public string NamaDosen { get; set; } = "";
        public string Tanggal { get; set; } = "";
        public string JamMulai { get; set; } = "";
        public string JamSelesai { get; set; } = "";
        public string Metode { get; set; } = "";
        public string Lokasi { get; set; } = "";
        public string Keterangan { get; set; } = "";
        public string StatusJadwal { get; set; } = "";
    }
}
