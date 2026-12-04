# YMH219-ImageClassifier

Nesne Tabanli Programlama (YMH 219) dersi kapsaminda gelistirilen, ML.NET (Microsoft.ML, Microsoft.ML.Vision, Microsoft.ML.ImageAnalytics) ile goruntu siniflandirma yapan Windows Forms uygulamasidir.

## Kullanilan Teknolojiler
* C# ve .NET Windows Forms
* Microsoft.ML, Microsoft.ML.Vision, Microsoft.ML.ImageAnalytics, SciSharp.TensorFlow.Redist
* Veri seti: dataset/ klasoru altinda etiketli goruntu siniflari (Kedi, Kopek)
* Egitim ortami: Yerel bilgisayar, MobileNetV2 mimarisi

## Kurulum ve Calistirma Adimlari
1. Depoyu bilgisayara klonlayin: git clone https://github.com/elifbaburhan/YMH219-ImageClassifier.git
2. Cozum veya proje dosyasini Visual Studio ile acin ve NuGet paketlerini geri yukleyin.
3. Modeli Egit butonu ile modeli egitin ve Goruntu Sec ile tahmin alin.

## Temel Ozellikler
* Etiketli goruntu veri setiyle ML.NET model egitimi ve tahmini
* Secilen goruntunun PictureBox uzerinde gosterilmesi
* Tahmin edilen kategori, guven skoru ve tum siniflarin olasiliklarinin listelenmesi
* Eksik veya bozuk dosya/model icin try/catch hata yonetimi

## Ekran Goruntuleri
![Siniflandirma Ekrani 1](screenshots/classifier1.png)
![Siniflandirma Ekrani 2](screenshots/classifier2.png)

## Bilinen Sinirlamalar / Gelistirme Notlari
* Kucuk veri setiyle egitildigi icin yeni veya farkli acili goruntulerde guven skoru degisebilir.

## Ogrenci Bilgileri
* **Ad - Soyad:** Elif Baburhan
* **Ogrenci Numarasi:** 250541022
