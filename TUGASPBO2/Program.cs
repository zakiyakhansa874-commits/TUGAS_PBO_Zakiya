namespace InilahTugasPboSaya
{
    class Karyawan
    {
        public string Nama { get; set; }
        public double Gaji { get; set; }

        public Karyawan(string nama, double gaji)
        {
            this.Nama = nama;
            this.Gaji = gaji;
        }

        public virtual void Kerja()
        {
            Console.WriteLine($"{Nama} sedang bekerja di kantor ");
        }

        public virtual void InfoKaryawan()
        {
            Console.WriteLine($"Nama: {Nama} & Gaji: {Gaji}");
        }
    }
    class Tetap : Karyawan
    {
        public double Tunjangan { get; set; }

        public Tetap(string nama, double gaji, double tunjangan) : base(nama, gaji)
        {
            this.Tunjangan = tunjangan;
        }

        public double HitungGajiTotal()
        {
            return Gaji + Tunjangan;
        }

        public override void InfoKaryawan()
        {
            Console.WriteLine($"[KARYAWAN TETAP] Namanya {Nama} memiliki gaji sebesar Rp{Gaji} dan juga Tunjangan sebanyak Rp{Tunjangan} sehingga totalnya Rp{HitungGajiTotal()} ");
        }
    }
    class Kontrak : Karyawan
    {
        public int Durasi { get; set; }

        public Kontrak(string nama, double gaji, int durasi, double tunjangan) : base(nama, gaji)
        {
            this.Durasi = durasi;
        }

        public void CekKontrak()
        {
            Console.WriteLine($"{Nama} kontrak selama {Durasi} bulan.");
        }
        public override void InfoKaryawan()
        {
            Console.WriteLine($"[MANAGER] Nama: {Nama} | Gaji: {Gaji} ");
        }
    }
    class Manager : Tetap
    {
        public Manager(string nama, double gaji, double tunjangan) : base(nama, gaji, tunjangan) { }

        public void Memimpin()
        {
            Console.WriteLine($"{Nama} sebagai manager saya sedang memimpin meeting pada hari ini ");
        }

        public void KerjakanTugas()
        {
            Console.WriteLine($"Manager kita yakni {Nama} sedang mengerjakan perintah direktur ");
        }

        public override void InfoKaryawan()
        {
            Console.WriteLine($"[MANAGER] Nama: {Nama} | Gaji: {Gaji} | Tunjangan: {Tunjangan} | Total: {HitungGajiTotal()}");
        }
    }
    class Staff : Tetap
    {
        public Staff(string nama, double gaji, double tunjangan) : base(nama, gaji, tunjangan) { }

        public void Memimpin()
        {
            Console.WriteLine($"{Nama} sedang memimpin jalannya proyek");
        }

        public void KerjakanTugas()
        {
            Console.WriteLine($"Staff IT kita bernama {Nama} sedang ngoding brutal ");
        }

        public override void InfoKaryawan()
        {
            Console.WriteLine($"[STAFF] Nama: {Nama} | Gaji: {Gaji} | Tunjangan: {Tunjangan} | Total: {HitungGajiTotal()}");
        }
    }
    class Magang : Kontrak
    {
        public Magang(string nama, double gaji, int durasi, double tunjangan) : base(nama, gaji, durasi, tunjangan) { }
        public void Belajar()
        {
            Console.WriteLine($"Pegawai magang {Nama} sedang mengerjakan proyek.");
        }
        public override void InfoKaryawan()
        {
            Console.WriteLine($"[MAGANG] Nama: {Nama} | Gaji: {Gaji} | Durasi: {Durasi} bulan");
        }
    }
    class Freelancer : Kontrak
    {
        public Freelancer(string nama, double gaji, int durasi, double tunjangan) : base(nama, gaji, durasi, tunjangan) { }

        public void AmbilProyek()
        {
            Console.WriteLine($"Freelancer {Nama} sedang mengambil proyek baru.");
        }

        public override void InfoKaryawan()
        {
            Console.WriteLine($"[FREELANCER] Nama: {Nama} | Gaji: {Gaji} | Durasi: {Durasi} bulan");
        }
    }
    class Perusahaan
    {
        private List<Karyawan> daftarKaryawan = new List<Karyawan>();

        public void TambahKaryawan(Karyawan k)
        {
            daftarKaryawan.Add(k);
            Console.WriteLine($"✓ {k.Nama} berhasil ditambahkan.");
        }

        public void DaftarKaryawan()
        {
            Console.WriteLine("\n========== DAFTAR KARYAWAN ==========");
            foreach (var k in daftarKaryawan)
            {
                k.InfoKaryawan();
            }
            Console.WriteLine("=====================================\n");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Perusahaan p = new Perusahaan();

            Manager m1 = new Manager("Andi", 10000000, 3000000);
            Staff s1 = new Staff("Budi", 5000000, 1000000);
            Magang m2 = new Magang("Zaki", 7000000, 45, 5000000);
            Freelancer f1 = new Freelancer("Mirza", 6000000, 90, 6000000);
            Karyawan k = new Staff("Bi", 5000000, 1000000);
            k.Kerja();
            p.TambahKaryawan(m1);
            p.TambahKaryawan(s1);
            p.TambahKaryawan(m2);
            p.TambahKaryawan(f1);


            p.DaftarKaryawan();
            m1.Memimpin(); 
            s1.KerjakanTugas();
            f1.AmbilProyek();
            f1.CekKontrak();
        }
    }

}
