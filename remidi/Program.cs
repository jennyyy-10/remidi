using System;

// ABSTRACT CLASS
abstract class TiketWisata
{
    private string namaPengunjung = "";
    private string idTiket = "";
    private string wahanaUtama = "";

    // (Getter & Setter)
    public string NamaPengunjung
    {
        get { return namaPengunjung; }
        set { namaPengunjung = value; }
    }

    public string IdTiket
    {
        get { return idTiket; }
        set { idTiket = value; }
    }

    public string WahanaUtama
    {
        get { return wahanaUtama; }
        set { wahanaUtama = value; }
    }

    // Constructor
    public TiketWisata(string namaPengunjung, string idTiket, string wahanaUtama)
    {
        NamaPengunjung = namaPengunjung;
        IdTiket = idTiket;
        WahanaUtama = wahanaUtama;
    }

    // Method umum
    public void TampilInfo()
    {
        Console.WriteLine($"Pengunjung: {NamaPengunjung} | Tiket: {IdTiket} | Wahana: {WahanaUtama}");
    }

    // Method abstrak
    public abstract double HitungTotalTiket(int jumlahTiket);
}

// KELAS TURUNAN WEEKDAY
class TiketWeekday : TiketWisata
{
    public double HargaMasuk { get; set; }

    public TiketWeekday(string namaPengunjung, string idTiket,
        string wahanaUtama, double hargaMasuk)
        : base(namaPengunjung, idTiket, wahanaUtama)
    {
        HargaMasuk = hargaMasuk;
    }

    public override double HitungTotalTiket(int jumlahTiket)
    {
        return jumlahTiket * HargaMasuk;
    }
}

// KELAS TURUNAN WEEKEND
class TiketWeekend : TiketWisata
{
    public double HargaMasuk { get; set; }
    public double BiayaTerusanWahana { get; set; }

    public TiketWeekend(string namaPengunjung, string idTiket,
        string wahanaUtama, double hargaMasuk,
        double biayaTerusanWahana)
        : base(namaPengunjung, idTiket, wahanaUtama)
    {
        HargaMasuk = hargaMasuk;
        BiayaTerusanWahana = biayaTerusanWahana;
    }

    public override double HitungTotalTiket(int jumlahTiket)
    {
        return (jumlahTiket * HargaMasuk) + BiayaTerusanWahana;
    }
}

// COMPOSITION
class RiwayatKunjungan
{
    public string JenisTiket { get; set; }
    public int JumlahTiket { get; set; }
    public string TanggalKunjungan { get; set; }

    public RiwayatKunjungan(string jenisTiket, int jumlahTiket, string tanggalKunjungan)
    {
        JenisTiket = jenisTiket;
        JumlahTiket = jumlahTiket;
        TanggalKunjungan = tanggalKunjungan;
    }

    public void CetakRiwayat()
    {
        Console.WriteLine($"1. {JenisTiket} | {JumlahTiket} tiket | {TanggalKunjungan}");
    }
}

// MAIN PROGRAM
class Program
{
    static void Main(string[] args)
    {
        // Data sesuai contoh output
        TiketWeekend tiket = new TiketWeekend(
            "Feri",
            "TW001",
            "Roller Coaster",
            50000,
            25000  
        );

        int jumlahTiket = 4;

        RiwayatKunjungan riwayat = new RiwayatKunjungan(
            "Weekend",
            jumlahTiket,
            "18-10-2025"
        );

        tiket.TampilInfo();
        Console.WriteLine($"Total Tiket: Rp {tiket.HitungTotalTiket(jumlahTiket)}");
        riwayat.CetakRiwayat();
    }
}
