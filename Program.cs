using System;

class Program
{
    static double HesaplaDesi(double en, double boy, double yukseklik)
    {
        return (en * boy * yukseklik) / 3000.0;
    }

    static (string Sinif, double BazUcret) SinifBelirle(double desi)
    {
        if (desi <= 5) return ("Küçük", 90);
        if (desi <= 15) return ("Orta", 140);
        return ("Büyük", 210);
    }

    static double HesaplaAktarmaRecursive(int aktarmaSayisi)
    {
        if (aktarmaSayisi <= 0) return 0;
        return 35 + HesaplaAktarmaRecursive(aktarmaSayisi - 1);
    }

    static double OkuPozitifDouble(string mesaj)
    {
        double deger;
        Console.Write(mesaj);
        while (!double.TryParse(Console.ReadLine(), out deger) || deger <= 0)
        {
            Console.Write("Geçersiz değer! Pozitif sayı girin: ");
        }
        return deger;
    }

    static void Main()
    {
        string[] takipKodlari = new string[50];
        string[] alicilar = new string[50];
        double[] ucretler = new double[50];
        int adet = 0;

        while (true)
        {
            Console.Write("\nTakip Kodu: ");
            string takip = (Console.ReadLine() ?? "").Trim();

            Console.Write("Alıcı Adı Soyadı: ");
            string alici = (Console.ReadLine() ?? "").Trim();

            double en = OkuPozitifDouble("En (cm): ");
            double boy = OkuPozitifDouble("Boy (cm): ");
            double yukseklik = OkuPozitifDouble("Yükseklik (cm): ");

            int aktarma;
            Console.Write("Aktarma bölgesi sayısı: ");
            while (!int.TryParse(Console.ReadLine(), out aktarma) || aktarma < 0)
            {
                Console.Write("Geçersiz değer! 0 veya pozitif tam sayı girin: ");
            }

            double desi = HesaplaDesi(en, boy, yukseklik);
            var (sinif, bazUcret) = SinifBelirle(desi);
            double ekUcret = HesaplaAktarmaRecursive(aktarma);
            double toplam = bazUcret + ekUcret;

            takipKodlari[adet] = takip;
            alicilar[adet] = alici;
            ucretler[adet] = toplam;
            adet++;

            Console.WriteLine($"Desi: {desi:F2} | Sınıf: {sinif} | Taban: {bazUcret} TL | Aktarma: {ekUcret} TL | Toplam: {toplam:F2} TL");

            Console.Write("Yeni kargo eklemek ister misiniz? (e/h): ");
            string devam = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (devam != "e" || adet >= 50) break;
        }

        double[] siraliUcretler = new double[adet];
        Array.Copy(ucretler, siraliUcretler, adet);
        Array.Sort(siraliUcretler);

        Console.WriteLine("\nÜcrete Göre Sıralı Tutarlar:");
        for (int i = 0; i < siraliUcretler.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {siraliUcretler[i]:F2} TL");
        }

        Console.Write("\nAranacak takip kodu veya alıcı adı: ");
        string aranan = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        bool bulundu = false;

        for (int i = 0; i < adet; i++)
        {
            if (takipKodlari[i].ToLowerInvariant().Contains(aranan) || alicilar[i].ToLowerInvariant().Contains(aranan))
            {
                Console.WriteLine($"Bulundu -> Takip: {takipKodlari[i]} | Alıcı: {alicilar[i]} | Tutar: {ucretler[i]:F2} TL");
                bulundu = true;
            }
        }

        if (!bulundu)
        {
            Console.WriteLine("Eşleşen kayıt bulunamadı.");
        }
        Console.WriteLine($"\nToplam kayıt: {adet}");
    }
}
