using System;

public class Penjumlahan
{
    public void JumlahTigaAngka<T>(T a, T b, T c)
    {
        dynamic angka1 = a;
        dynamic angka2 = b;
        dynamic angka3 = c;
        Console.WriteLine("Hasil: " + (angka1 + angka2 + angka3));
    }
}

class Program
{
    static void Main(string[] args)
    {
        Penjumlahan jumlah = new Penjumlahan();
        jumlah.JumlahTigaAngka<int>(13, 02, 22);
    }
}