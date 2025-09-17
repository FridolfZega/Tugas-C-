using System;
using System.Collections.Generic;

public class Karyawan
{
    private string nama;
    private string alamat;
    private string telepon;

    public Karyawan(string nama, string alamat, string telepon)
    {
        this.nama = nama;
        this.alamat = alamat;
        this.telepon = telepon;
    }

    public void SetNama(string nama) { this.nama = nama; }
    public string GetNama() { return nama; }

    public void SetAlamat(string alamat) { this.alamat = alamat; }
    public string GetAlamat() { return alamat; }

    public void SetTelepon(string telepon) { this.telepon = telepon; }
    public string GetTelepon() { return telepon; }

    // Method virtual gaji agar bisa dioverride
    public virtual double Gaji()
    {
        return 1000000; // default
    }

    public override string ToString()
    {
        return $"Nama: {nama}, Alamat: {alamat}, Telepon: {telepon}";
    }
}

// ================== Subclass PartTime ==================
public class PartTime : Karyawan
{
    private int jamKerja;
    private double upah;

    public PartTime(string nama, string alamat, string telepon, int jamKerja, double upah)
        : base(nama, alamat, telepon)
    {
        this.jamKerja = jamKerja;
        this.upah = upah;
    }

    public override double Gaji()
    {
        return jamKerja * upah;
    }

    public override string ToString()
    {
        return base.ToString() + $", Status: Part Time, Jam Kerja: {jamKerja}, Upah: {upah}, Gaji: {Gaji()}";
    }
}

// ================== Subclass FullTime ==================
public class FullTime : Karyawan
{
    private double gajiBulanan;
    private int uangLembur;
    private int lamaLembur;

    public FullTime(string nama, string alamat, string telepon, double gajiBulanan, int uangLembur, int lamaLembur)
        : base(nama, alamat, telepon)
    {
        this.gajiBulanan = gajiBulanan;
        this.uangLembur = uangLembur;
        this.lamaLembur = lamaLembur;
    }

    public override double Gaji()
    {
        return gajiBulanan + (uangLembur * lamaLembur);
    }

    public override string ToString()
    {
        return base.ToString() + $", Status: Full Time, Gaji Bulanan: {gajiBulanan}, Lembur: {lamaLembur} x {uangLembur}, Gaji: {Gaji()}";
    }
}

// ================== Main Program ==================
public class MainProgram
{
    public static void Main(string[] args)
    {
        List<Karyawan> daftarKaryawan = new List<Karyawan>();
        bool jalan = true;

        while (jalan)
        {
            Console.WriteLine("\n==== MENU UTAMA ====");
            Console.WriteLine("1. Input Data");
            Console.WriteLine("2. Keluar");
            Console.Write("Pilihan Anda : ");
            string pilihan = Console.ReadLine();

            if (pilihan == "1")
            {
                Console.Write("Masukkan Nama   : ");
                string nama = Console.ReadLine();
                Console.Write("Masukkan Alamat : ");
                string alamat = Console.ReadLine();
                Console.Write("Masukkan Telepon: ");
                string telepon = Console.ReadLine();

                Console.Write("Masukkan 1 jika Part Time, 2 jika Full Time: ");
                int status = int.Parse(Console.ReadLine());

                if (status == 1)
                {
                    Console.Write("Masukkan Jam Kerja: ");
                    int jam = int.Parse(Console.ReadLine());
                    Console.Write("Masukkan Upah per Jam: ");
                    double upah = double.Parse(Console.ReadLine());

                    daftarKaryawan.Add(new PartTime(nama, alamat, telepon, jam, upah));
                }
                else if (status == 2)
                {
                    Console.Write("Masukkan Gaji Bulanan: ");
                    double gajiBulanan = double.Parse(Console.ReadLine());
                    Console.Write("Masukkan Uang Lembur: ");
                    int uangLembur = int.Parse(Console.ReadLine());
                    Console.Write("Masukkan Lama Lembur: ");
                    int lamaLembur = int.Parse(Console.ReadLine());

                    daftarKaryawan.Add(new FullTime(nama, alamat, telepon, gajiBulanan, uangLembur, lamaLembur));
                }

                Console.Write("\nApakah ingin mengulang input data? (y/n): ");
                string ulang = Console.ReadLine().ToLower();

                if (ulang != "y")
                {
                    Console.WriteLine("\n=== DATA KARYAWAN ===");
                    foreach (var k in daftarKaryawan)
                    {
                        Console.WriteLine(k);
                    }
                    jalan = false;
                }
            }
            else if (pilihan == "2")
            {
                jalan = false;
            }
        }

        Console.WriteLine("Program selesai.");
    }
}
