using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Proje_geliştirme
{
    internal class Program
    {
        static List<string[]> Ogrenciler = new List<string[]>();
        static void Main(string[] args)
        {

            if (DosyaOku()==false)
            {
                Console.WriteLine("Program Başlatılamadı.");
                Console.ReadKey();
                return;
            }

            while (true)
            {

                Console.Clear();
                Console.WriteLine("Öğrenci Yönetim Sistemi");
                Console.WriteLine("[1] Öğrenci Ekle");
                Console.WriteLine("[2]Öğrencileri Listele");
                Console.WriteLine("[3]Öğrenci Ara");
                Console.WriteLine("[4]Öğrenci Sil");
                Console.WriteLine("[5]Öğrenci Güncelle");
                Console.WriteLine("[6]Sınıf İstatistikleri");
                Console.WriteLine("[7]Öğrencileri Kaydet");
                Console.WriteLine("[0]Çıkış");
                Console.Write("Seçiminiz:");
                string secim = Console.ReadLine();
                switch (secim)
                {
                    case "1":
                        OgrenciEkle();
                        break;
                    case "2":
                        OgrencileriListele();
                        break;
                    case "3":
                        OgrenciAra();
                        break;
                    case "4":
                        ogrencisil();
                        break;
                    case "5":
                        OgrenciGüncelle();
                        break;
                    case "6":
                        SinifIstatisikleri();
                        break;
                    case "7":
                        DosyaKayıt();
                        break;
                    case "0":
                        Console.WriteLine("Çıkış");
                        return;
                    default:
                        Console.WriteLine("Geçersiz Seçim");
                        break;
                }
                Console.WriteLine("\nMenüye Dönmek İçin Bir Tuşa Basınız.");
                Console.ReadKey();
            }

        }
        static int C(string mesaj)
        {
            int not;

            while (true)
            {
                try
                {
                    Console.Write(mesaj);
                    not = Convert.ToInt32(Console.ReadLine());

                    if (not < 0 || not > 100)
                    {
                        Console.WriteLine("Geçersiz Not");
                    }
                    else
                    {
                        return not;
                    }
                }
                catch
                {
                    Console.WriteLine("Lütfen Sayı Giriniz");

                }
            }
        }
        static double OrtalamaHesaplama(int Vize, int Final)
        {
            double Ortalama = Vize * 0.4 + Final * 0.6;

            return Ortalama;
        }
        static string HarfNotuHesaplama(Double Ortalama)
        {
            if (Ortalama >= 90)
            {
                return "AA";
            }
            else if (Ortalama >= 85)
            {
                return "BA";
            }
            else if (Ortalama >= 80)
            {
                return "BB";
            }
            else if (Ortalama >= 70)
            {
                return "CB";
            }
            else if (Ortalama >= 60)
            {
                return "CC";
            }
            else if (Ortalama >= 50)
            {
                return "DC";
            }
            else if (Ortalama >= 45)
            {
                return "DD";
            }
            else
            {
                return "FF";
            }
        }
        static void OgrenciEkle()
        {
            String ad = AdAl("Adınız:");

            int Vize = C("Vize Notunuz:");
            int Final = C("Final Notunuz:");
            double Ortalama = OrtalamaHesaplama(Vize, Final);
            String HarfNotu = HarfNotuHesaplama(Ortalama);



            if (Ortalama >= 60)
            {
                Console.WriteLine("Geçtiniz.");
            }
            else
            {
                Console.WriteLine("Kaldınız.");
            }

            Console.WriteLine("Öğrenci:" + ad);
            Console.WriteLine("Ortalama:" + Ortalama);
            Console.WriteLine("Harf Notu:" + HarfNotu);
            string[] kayıt = new string[5];
            kayıt[0] = ad;
            kayıt[1] = Vize.ToString();
            kayıt[2] = Final.ToString();
            kayıt[3] = Ortalama.ToString();
            kayıt[4] = HarfNotu;

            Ogrenciler.Add(kayıt);
            DosyaKayıt();

        }
        static void OgrencileriListele()
        {
            if (Ogrenciler.Count == 0)
            {
                Console.WriteLine("Henüz Kayıtlı Öğrenci Bulunmuyor");
            }
            else
            {
                foreach (string[] ogrenci in Ogrenciler)
                {
                    Console.WriteLine("Öğrenci:" + ogrenci[0]);
                    Console.WriteLine("Vize:" + ogrenci[1]);
                    Console.WriteLine("Final:" + ogrenci[2]);
                    Console.WriteLine("Ortalama:" + ogrenci[3]);
                    Console.WriteLine("Harf Notu:" + ogrenci[4]);

                    Console.WriteLine("-------------------");

                }
            }
        }
        static void OgrenciAra()
        {
            Console.WriteLine("Aranacak Öğrenci");
            String aranan = Console.ReadLine().Trim().ToLower();

            bool bulundu = false;

            foreach (string[] ogrenci in Ogrenciler)
            {
                if (ogrenci[0].ToLower().Contains(aranan))
                {
                    bulundu = true;

                    Console.WriteLine("Öğrenci:" + ogrenci[0]);
                    Console.WriteLine("Vize:" + ogrenci[1]);
                    Console.WriteLine("Final:" + ogrenci[2]);
                    Console.WriteLine("Ortalama:" + ogrenci[3]);
                    Console.WriteLine("Harf Notu:" + ogrenci[4]);

                }
            }
        }
        static void ogrencisil()
        {
            Console.WriteLine("0 - iptal");
            Console.Write("Silinecek Öğrenci Numarası:");

            try
            {
                int secim = Convert.ToInt32(Console.ReadLine());

                if (Ogrenciler.Count == 0)
                {
                    Console.WriteLine("Silinecek Öğrenci Bulunamıyor");
                    return;
                }
                for (int i = 0; i < Ogrenciler.Count; i++)
                {
                    Console.WriteLine((i + 1) + "-" + Ogrenciler[i][0]);
                }
                if (secim == 0)
                {
                    return;
                }
                if (secim < 1 || secim > Ogrenciler.Count)
                {
                    Console.WriteLine("Geçersiz Öğrenci Numarası");
                    return;
                }
                string silinen = Ogrenciler[secim - 1][0];
                Ogrenciler.RemoveAt(secim - 1);
                Console.WriteLine(silinen + "Başarıyla silindi");
            }
            catch
            {
                Console.WriteLine("Lütfen Geçerli Bir Sayı Giriniz.");
            }
        }
        static void OgrenciGüncelle()
        {
            if (Ogrenciler.Count == 0)
            {
                Console.WriteLine("Güncellenecek Öğrenci Bulunamıyor.");
                return;
            }
            for (int i = 0; i < Ogrenciler.Count; i++)
            {
                Console.WriteLine(((i + 1) + "-" + Ogrenciler[i][0]));
            }
            Console.WriteLine("0 - iptal");
            Console.Write("Güncellenecek Öğrenci Numarası:");

            try
            {



                int secim = Convert.ToInt32(Console.ReadLine());

                if (secim == 0)
                {
                    return;
                }
                if (secim < 1 || secim > Ogrenciler.Count)
                {
                    Console.WriteLine("Geçersiz Öğrenci Numarası");
                    return;
                }
                int index = secim - 1;

                Console.WriteLine("Mevcut ad:" + Ogrenciler[index][0]);
                Console.WriteLine("Mevcut Vize:" + Ogrenciler[index][1]);
                Console.WriteLine("Mevcut final:" + Ogrenciler[index][2]);

                Console.WriteLine("Yeni Ad");
                String ad = Console.ReadLine();

                int vize = C("Yeni Vize:");
                int final = C("Yeni Final:");

                double ortalama = OrtalamaHesaplama(vize, final);
                string HarfNotu = HarfNotuHesaplama(ortalama);
                Ogrenciler[index][0] = ad;
                Ogrenciler[index][1] = vize.ToString();
                Ogrenciler[index][2] = final.ToString();
                Ogrenciler[index][3] = ortalama.ToString();
                Ogrenciler[index][4] = HarfNotu;

                Console.WriteLine("Öğrenci Başarıyla Güncellendi");

            }
            catch
            {
                Console.WriteLine("Hatalı Giriş Yaptınız");
            }
        }
        static void SinifIstatisikleri()
        {
            if (Ogrenciler.Count == 0)
            {
                Console.WriteLine("Kayıtlı Öğrenci Bulunamadı");
                return;
            }
            double toplam = 0;
            double enYuksek = -1;
            double enDusuk = 101;

            int gecen = 0;
            int kalan = 0;

            string enBasarali = "";
            string enDusukOgrenci = "";

            foreach (string[] ogrenci in Ogrenciler)
            {
                double ortalama = Convert.ToDouble(ogrenci[3]);
                toplam += ortalama;

                if (ortalama >= 60)
                {
                    gecen++;
                }
                else
                {
                    kalan++;
                }
                if (ortalama > enYuksek) ;
                enYuksek = ortalama;
                enBasarali = ogrenci[0];
            }
            double sinifOrtalama = toplam / Ogrenciler.Count;
            double basariOrani = (double)gecen / Ogrenciler.Count * 100;
            Console.WriteLine("Toplam Öğrenci:" + Ogrenciler.Count);
            Console.WriteLine("Sınıf ortalaması:" + sinifOrtalama);
            Console.WriteLine("Geçen öğrenci:" + gecen);
            Console.WriteLine("Kalan Öğrenci:" + kalan);
            Console.WriteLine("En Başarılı Öğrenci:" + enBasarali);
            Console.WriteLine("En Düşük Ortalamalı Öğrenci:" + enDusukOgrenci);
            Console.WriteLine("Başarı Oranı:" + basariOrani);


        }
        static void DosyaKayıt()
        {
            try
            {
                using (StreamWriter yazici = new StreamWriter("ogrenciler.txt"))
                {

                    foreach (string[] ogrenci in Ogrenciler)
                    {
                        string satir = ogrenci[0] + ";" +
                                       ogrenci[1] + ";" +
                                       ogrenci[2] + ";" +
                                       ogrenci[3] + ";" +
                                       ogrenci[4];

                        yazici.WriteLine(satir);
                    }
                }



                Console.WriteLine("Öğrenciler Başarıyla Kaydedildi");
            }
            catch
            {
                Console.WriteLine("Dosya Kaydedilirken Hata Oluştu!");
            }

        }
        static bool DosyaOku()
        {
            try
            {
                if (File.Exists("ogrenciler.txt") == false)
                {
                    return true;
                }
                using (StreamReader okuyucu = new StreamReader("ogrenciler.txt")) 
                {

                    while (okuyucu.EndOfStream == false)
                    {
                        string satir = okuyucu.ReadLine();
                        string[] kayit = satir.Split(';');

                        if (kayit.Length == 5)
                        {
                            Ogrenciler.Add(kayit);
                        }
                        else
                        {
                            Console.WriteLine("Hatalı Giriş Kaydı!");
                            return false;
                        }
                    }
                }
                return true;
            }
            catch
            {
                Console.WriteLine("Dosya Okunurken Hata Oluştu!");
                return false;
            }
            
            }
        static string AdAl(string mesaj)
            {
                while (true)
                {
                    Console.WriteLine(mesaj);
                    string ad = Console.ReadLine();

                    if (string.IsNullOrEmpty(ad))
                    {
                        Console.WriteLine("Öğrenci Adı Boş Bırakılamaz!");
                    }
                    else if (ad.Contains(";"))
                    {
                        Console.WriteLine("Geçersiz Karakter Kullanıldı!");
                    }
                    else
                    {
                        return ad.Trim();
                    }
                }
            }
        }
    }