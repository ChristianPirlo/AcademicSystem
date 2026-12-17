using SQLite;

namespace AcademicApp.Shared.Services;

public class OfflineKonsultasi
{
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

public class OfflineMahasiswa
{
    public int MahasiswaId { get; set; }
    public string Nim { get; set; } = "";
    public string NamaMahasiswa { get; set; } = "";
    public string Email { get; set; } = "";
    public int Angkatan { get; set; }
    public int DosenId { get; set; }
    public string NamaDosenWali { get; set; } = "";
}

public class OfflineDraft
{
    public int DraftId { get; set; }
    public int MahasiswaId { get; set; }
    public int JadwalKonsultasiId { get; set; }
    public string Topik { get; set; } = "";
    public string Deskripsi { get; set; } = "";
    public string TanggalDisimpan { get; set; } = "";
}

// MODEL JADWAL KONSULTASI OFFLINE
public class OfflineJadwal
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

public interface IOfflineDatabase
{
    // RIWAYAT KONSULTASI
    Task SimpanRiwayatAsync(OfflineKonsultasi data);

    Task<List<OfflineKonsultasi>> AmbilRiwayatAsync(
        int mahasiswaId);

    // DATA MAHASISWA
    Task SimpanMahasiswaAsync(OfflineMahasiswa data);

    Task<List<OfflineMahasiswa>> AmbilMahasiswaAsync();

    // DRAFT KONSULTASI
    Task SimpanDraftAsync(OfflineDraft data);

    Task<List<OfflineDraft>> AmbilDraftAsync(
        int mahasiswaId);

    Task HapusDraftAsync(int draftId);

    // JADWAL KONSULTASI OFFLINE
    Task SimpanJadwalAsync(OfflineJadwal data);

    Task<List<OfflineJadwal>> AmbilJadwalAsync(
        int dosenId);
}
