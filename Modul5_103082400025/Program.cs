using System;
using System.Collections.Generic;

namespace Modul5_103082400025
{
    public class Penjumlahan
    {
        public void JumlahTigaAngka<T>(T a, T b, T c)
        {
            dynamic angka1 = a;
            dynamic angka2 = b;
            dynamic angka3 = c;
            Console.WriteLine("Hasil penjumlahan: " + (angka1 + angka2 + angka3));
        }
    }

    public class SimpleDataBase<T>
    {
        private List<T> storedData;
        private List<DateTime> inputDates;

        public SimpleDataBase()
        {
            storedData = new List<T>();
            inputDates = new List<DateTime>();
        }

        public void AddNewData(T data)
        {
            storedData.Add(data);
            inputDates.Add(DateTime.UtcNow);
        }

        public void PrintAllData()
        {
            for (int i = 0; i < storedData.Count; i++)
            {
                Console.WriteLine($"Data {i + 1} berisi: {storedData[i]}, yang disimpan pada waktu UTC: {inputDates[i]}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Menggunakan tipe data double karena akhiran NIM adalah 5
            Penjumlahan jumlah = new Penjumlahan();
            // Mengambil 2 digit dari bagian depan NIM (10, 30, 82)
            jumlah.JumlahTigaAngka<double>(10.0, 30.0, 82.0); 

            Console.WriteLine(); // Spasi pemisah di console

            SimpleDataBase<double> db = new SimpleDataBase<double>();
            db.AddNewData(10.0);
            db.AddNewData(30.0);
            db.AddNewData(82.0);
            
            db.PrintAllData();
        }
    }
}