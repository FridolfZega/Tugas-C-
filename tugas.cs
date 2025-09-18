using System;
using System.Collections.Generic;

// ================== Kelas Karyawan ==================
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

    public virtual double Gaji()
    {
        return 1000000; // default
    }

    public override string ToString()
    {
        return $"Nama: {nama}, Alamat: {alamat}, Telepon: {telepon}";
    }
}

// ================== Kelas PartTime ==================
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
        return base.ToString() +
               $", Status: Part Time, Jam Kerja: {jamKerja}, Upah: {upah}, Gaji: {Gaji()}";
    }
}

// ================== Kelas FullTime ==================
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
        return base.ToString() +
               $", Status: Full Time, Gaji Bulanan: {gajiBulanan}, Lembur: {lamaLembur} x {uangLembur}, Gaji: {Gaji()}";
    }
}

// ================== Main Program ==================
public class MainProgram
{
    public static void Main(string[] args)
    {
        List<Karyawan> daftarKaryawan = new List<Karyawan>();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n==== MENU UTAMA ====");
            Console.WriteLine("1. Input Data");
            Console.WriteLine("2. Keluar");
            Console.Write("Pilihan Anda : ");
            string pilihan = Console.ReadLine();

            if (pilihan == "1")
            {
                bool ulangi = true;
                while (ulangi)
                {
                    Console.Write("\nMasukan Nama: ");
                    string nama = Console.ReadLine();

                    Console.Write("Masukan Alamat: ");
                    string alamat = Console.ReadLine();

                    Console.Write("Masukan Telepon: ");
                    string telepon = Console.ReadLine();

                    Console.Write("Masukan Status Karyawan (1 = Part Time, 2 = Full Time): ");
                    string status = Console.ReadLine();

                    Karyawan k = null;

                    if (status == "1")
                    {
                        Console.Write("Masukan Jam Kerja: ");
                        int jamKerja = int.Parse(Console.ReadLine());

                        Console.Write("Masukan Upah per Jam: ");
                        double upah = double.Parse(Console.ReadLine());

                        k = new PartTime(nama, alamat, telepon, jamKerja, upah);
                        daftarKaryawan.Add(k);
                    }
                    else if (status == "2")
                    {
                        Console.Write("Masukan Gaji Bulanan: ");
                        double gajiBulanan = double.Parse(Console.ReadLine());

                        Console.Write("Masukan Lama Lembur: ");
                        int lamaLembur = int.Parse(Console.ReadLine());

                        Console.Write("Masukan Uang Lembur per Jam: ");
                        int uangLembur = int.Parse(Console.ReadLine());

                        k = new FullTime(nama, alamat, telepon, gajiBulanan, uangLembur, lamaLembur);
                        daftarKaryawan.Add(k);
                    }
                    else
                    {
                        Console.WriteLine("Status tidak valid!");
                        continue;
                    }

                    // tampilkan data yang baru dimasukkan
                    Console.WriteLine("\n=== DATA BARU BERHASIL DITAMBAHKAN ===");
                    Console.WriteLine(k);

                    Console.Write("\nApakah ingin mengisi data lagi? (y/n): ");
                    string jawab = Console.ReadLine().ToLower();
                    if (jawab != "y") ulangi = false;
                }
            }
            else if (pilihan == "2")
            {
                Console.WriteLine("Program selesai. Terima kasih!");
                running = false;
            }
            else
            {
                Console.WriteLine("Pilihan tidak valid!");
            }
        }
    }
}
