using System;
using System.Collections.Generic;
using System.Linq;

class Film
{
    public string Isim { get; set; }
    public double ImdbPuani { get; set; }
}

class Program
{
    static void Main()
    {
        List<Film> filmler = new List<Film>();

        while (true)
        {
            // Film adı al
            Console.Write("Film Adı: ");
            string ad = Console.ReadLine();

            // IMDb puanı al
            double puan;
            while (true)
            {
                Console.Write("IMDb Puanı: ");
                if (double.TryParse(Console.ReadLine(), out puan))
                    break;
                Console.WriteLine("Geçerli bir sayı giriniz!");
            }

            // Film nesnesini ekle
            filmler.Add(new Film { Isim = ad, ImdbPuani = puan });

            // Yeni film eklemek istiyor mu?
            Console.Write("Yeni bir film eklemek istiyor musunuz? (E/H): ");
            string cevap = Console.ReadLine().Trim().ToLower();
            if (cevap == "h" || cevap == "hayır" || cevap == "hayir")
                break;
        }

        Console.WriteLine("\n=== Tüm Filmler ===");
        foreach (var f in filmler)
            Console.WriteLine($"{f.Isim} - {f.ImdbPuani}");

        Console.WriteLine("\n=== IMDb puanı 4 ile 9 arasında olan filmler ===");
        var filtrePuan = filmler.Where(f => f.ImdbPuani >= 4 && f.ImdbPuani <= 9);
        foreach (var f in filtrePuan)
            Console.WriteLine($"{f.Isim} - {f.ImdbPuani}");

        Console.WriteLine("\n=== İsmi 'A' ile başlayan filmler ===");
        var filtreA = filmler.Where(f => f.Isim.StartsWith("A", StringComparison.OrdinalIgnoreCase));
        foreach (var f in filtreA)
            Console.WriteLine($"{f.Isim} - {f.ImdbPuani}");
    }
}
