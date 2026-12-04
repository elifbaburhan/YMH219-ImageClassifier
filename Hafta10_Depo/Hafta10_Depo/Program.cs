using System;
using System.Collections.Generic;

namespace Hafta10_Depo
{
    // Kendi istisna sınıfımız
    class IndeksDisiHatasi : Exception
    {
        public IndeksDisiHatasi(string mesaj) : base(mesaj) { }
    }

    // Olay için temsilci
    delegate void ElemanEklendiHandler(object eleman);

    // Ödev: Yalnızca referans tipleri (class) kabul eden şablon sınıf
    class Depo<T> where T : class
    {
        private List<T> elemanlar = new List<T>();

        public event ElemanEklendiHandler ElemanEklendi;

        public int Sayi => elemanlar.Count;

        public void Ekle(T eleman)
        {
            elemanlar.Add(eleman);
            if (ElemanEklendi != null)
            {
                ElemanEklendi(eleman);
            }
        }

        public T Getir(int indeks)
        {
            if (indeks < 0 || indeks >= elemanlar.Count)
                throw new IndeksDisiHatasi($"Getir hatası - Geçersiz indeks: {indeks}");

            return elemanlar[indeks];
        }

        // Lab Görevi 1: Sil metodu
        public void Sil(int indeks)
        {
            if (indeks < 0 || indeks >= elemanlar.Count)
                throw new IndeksDisiHatasi($"Sil hatası - Geçersiz indeks: {indeks}");

            elemanlar.RemoveAt(indeks);
        }

        // Ödev: Tüm elemanları ekrana yazdıran Listele metodu
        public void Listele()
        {
            Console.WriteLine($"\n=== Depo<{typeof(T).Name}> Listesi (Adet: {elemanlar.Count}) ===");
            if (elemanlar.Count == 0)
            {
                Console.WriteLine("Depoda eleman bulunmuyor.");
                return;
            }

            for (int i = 0; i < elemanlar.Count; i++)
            {
                Console.WriteLine($"  {i}. {elemanlar[i]}");
            }
        }
    }

    // Ödevde kendi sınıfınızla test etmek için örnek referans tipi
    class Kitap
    {
        public string Ad { get; set; }
        public string Yazar { get; set; }

        public override string ToString() => $"{Ad} - {Yazar}";
    }

    class Program
    {
        static int toplamEklenenSayaci = 0;

        static void Bildir(object e)
        {
            Console.WriteLine($"  -> Yeni eleman eklendi: {e}");
        }

        // Lab Görevi 2: Olay için ikinci metot
        static void SayacArtir(object e)
        {
            toplamEklenenSayaci++;
            Console.WriteLine($"  -> Sayaç güncellendi: Toplam {toplamEklenenSayaci} ekleme yapıldı.");
        }

        static void Main(string[] args)
        {
            // ÖDEV GÖZLEMİ:
            // where T : class kısıtı yüzünden aşağıdaki satır DERLENMEZ (int değer tipidir):
            // Depo<int> sayilar = new Depo<int>();

            // string bir referans tipidir; bu yüzden çalışır:
            Depo<string> kelimeler = new Depo<string>();
            kelimeler.ElemanEklendi += Bildir;
            kelimeler.ElemanEklendi += SayacArtir; // Çoklu temsilci

            kelimeler.Ekle("algoritma");
            kelimeler.Ekle("veri yapıları");
            kelimeler.Ekle("koleksiyon");

            kelimeler.Listele();

            try
            {
                kelimeler.Sil(1);
                Console.WriteLine("\n1. indeks silindikten sonra:");
                kelimeler.Listele();

                // Hatalı erişim testi
                kelimeler.Getir(10);
            }
            catch (IndeksDisiHatasi hata)
            {
                Console.WriteLine($"\nİstisna yakalandı: {hata.Message}");
            }
            finally
            {
                Console.WriteLine("Kelimeler deposu işlemleri tamamlandı.");
            }

            // Kendi sınıfımızla (referans tipi) kullanım örneği
            Depo<Kitap> kitaplik = new Depo<Kitap>();
            kitaplik.ElemanEklendi += Bildir;
            kitaplik.ElemanEklendi += SayacArtir;

            kitaplik.Ekle(new Kitap { Ad = "Veri Yapılarına Giriş", Yazar = "A. Yılmaz" });
            kitaplik.Ekle(new Kitap { Ad = "Temiz Kod", Yazar = "Robert C. Martin" });

            kitaplik.Listele();

            try
            {
                kitaplik.Sil(5); // Hatalı indeks
            }
            catch (IndeksDisiHatasi hata)
            {
                Console.WriteLine($"\nİstisna yakalandı: {hata.Message}");
            }
            finally
            {
                Console.WriteLine("Kitaplık işlemleri tamamlandı.");
            }
        }
    }
}