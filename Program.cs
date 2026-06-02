using System;

List<Stand> daftarStand = new List<Stand>()
{
    new StandOutdoor("Outdoor-1", 400000),
    new StandOutdoor("Outdoor-2", 500000),
    new StandIndoor("Indoor-1", 700000),
    new StandIndoor("Indoor-2", 800000),
    new StandPremium("Premium-1", 1800000),
    new StandPremium("Premium-2", 2000000)
};
while (true)
{
    Console.Clear();
    Console.WriteLine("=== Moklet Expo Manegement Center ===");
    Console.WriteLine("\nDaftar List Stand Tersedia :");
    foreach (var stand in daftarStand)
    {
        if (stand.IsAvailable)
        {
            stand.TampilkanInfo();
        }
    }
    Console.WriteLine("1. Sewa\n2. Akhiri Sewa Stand\n3. Keluar");
    Console.Write("Pilihan: ");
    string pilihan = Console.ReadLine();

    switch (pilihan)
    {
        case "1":
            Console.Write("Masukkan nama stand: ");
            string namaSewa = Console.ReadLine();

            Stand standSewa = daftarStand.FirstOrDefault(s => s.NamaStand.Equals(namaSewa, StringComparison.OrdinalIgnoreCase));

            if (standSewa == null)
            {
                Console.WriteLine("Stand tidak ditemukan.");
            }
            else if (!standSewa.IsAvailable)
            {
                Console.WriteLine("Stand sedang tidak tersedia.");
            }
            else
            {
                Console.WriteLine($"Stand ditemukan: {standSewa.NamaStand}");
                Console.Write("Masukkan jumlah hari sewa: ");
                if (int.TryParse(Console.ReadLine(), out int hari) && hari > 0)
                {
                    // Memanggil method HitungTotal yang sudah dipolimorfisme otomatis
                    double totalBiaya = standSewa.HitungTotal(hari);
                    Console.WriteLine($"Total Biaya: Rp {totalBiaya}");

                    standSewa.UbahStatus(); // Mengubah status menjadi Disewa
                    Console.WriteLine($"Stand {standSewa.NamaStand} berhasil disewa selama {hari} hari.");
                }
                else
                {
                    Console.WriteLine("Jumlah hari tidak valid!");
                }
            }
            Console.WriteLine("Tekan ENTER...");
            Console.ReadLine();
            break;

        case "2":
            Console.WriteLine("\nDaftar Stand yang Sedang Disewa:");
            Console.WriteLine("---------------------------------------");

            // Menampilkan stand yang sedang disewa
            foreach (var stand in daftarStand)
            {
                if (!stand.IsAvailable)
                {
                    Console.WriteLine($"{stand.NamaStand}\tRp{stand.HargaSewaPerHari} / hari");
                }
            }
            Console.WriteLine("---------------------------------------");
            Console.Write("Masukkan nama stand: ");
            string namaAkhiri = Console.ReadLine();

            Stand standAkhiri = daftarStand.FirstOrDefault(s => s.NamaStand.Equals(namaAkhiri, StringComparison.OrdinalIgnoreCase));

            if (standAkhiri == null)
            {
                Console.WriteLine("Stand tidak ditemukan.");
            }
            else if (standAkhiri.IsAvailable)
            {
                Console.WriteLine("Stand belum disewa.");
            }
            else
            {
                standAkhiri.UbahStatus(); // Mengubah status kembali menjadi Tersedia
                Console.WriteLine($"Stand {standAkhiri.NamaStand} berhasil diakhiri!");
            }
            Console.WriteLine("Tekan ENTER...");
            Console.ReadLine();
            break;

        case "3":
            Console.WriteLine("Terima kasih telah menggunakan sistem ini.");
            return;

        default:
            Console.WriteLine("Pilihan menu tidak valid! Tekan ENTER...");
            Console.ReadLine();
            break;

    }
}
class Stand
{
    protected string _namaStand;
    protected double _hargaSewaPerHari;
    protected bool _isAvailable;

    // Perbaikan: isAvailable sekarang diisi sesuai parameter yang masuk
    public Stand(string namaStand, double hargaSewaPerHari, bool isAvailable)
    {
        _namaStand = namaStand;
        _hargaSewaPerHari = hargaSewaPerHari;
        _isAvailable = isAvailable;
    }

    public string NamaStand
    {
        get { return _namaStand; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nama stand tidak boleh kosong!");
            _namaStand = value;
        }
    }

    public double HargaSewaPerHari
    {
        get { return _hargaSewaPerHari; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Harga Sewa Tidak Boleh Negatif!");
            }
            else
            {
                _hargaSewaPerHari = value;
            }
        }
    }

    public bool IsAvailable
    {
        get { return _isAvailable; }
    }

    public void TampilkanInfo()
    {
        string status = _isAvailable ? "Tersedia" : "Tidak Tersedia !";
        Console.WriteLine($"{_namaStand} | Rp. {_hargaSewaPerHari} / hari | {status}");
    }

    public void UbahStatus()
    {
        _isAvailable = !_isAvailable;
    }

    public virtual double HitungTotal(int hari)
    {
        return _hargaSewaPerHari * hari;
    }
}

class StandOutdoor : Stand
{
    protected double _biayaTenda = 75000;

    public StandOutdoor(string namaStand, double hargaSewaPerHari)
    : base(namaStand, hargaSewaPerHari, true) { }

    public double BiayaTenda => _biayaTenda;

    public override double HitungTotal(int jumlahHari)
    {
        return (_hargaSewaPerHari * jumlahHari) + (_biayaTenda * jumlahHari);
    }
}

class StandIndoor : Stand
{
        protected double biayaListrik = 100000;

        public StandIndoor(string namaStand, double hargaSewaPerHari)
            : base(namaStand, hargaSewaPerHari, true) { }

        public double BiayaListrik
        {
            get { return biayaListrik; }
        }

        // Overriding method hitung total dengan rumus khusus Indoor
        public override double HitungTotal(int jumlahHari)
        {
            return (HargaSewaPerHari * jumlahHari) + (biayaListrik * jumlahHari);
        }
}

class StandPremium : Stand
{
    protected double biayaKeamanan = 300000;

    public StandPremium(string namaStand, double hargaSewaPerHari)
        : base(namaStand, hargaSewaPerHari, true) { }

    public double BiayaKeamanan
    {
        get { return biayaKeamanan; }
    }

    // Overriding method hitung total dengan rumus khusus Premium (Biaya Keamanan FLAT)
    public override double HitungTotal(int jumlahHari)
    {
        return (HargaSewaPerHari * jumlahHari) + biayaKeamanan;
    }
}
