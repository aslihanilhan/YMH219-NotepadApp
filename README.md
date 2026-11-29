# YMH219 - Not Defteri Uygulaması (NotepadApp)

**Öğrenci Adı Soyadı:** Aslıhan İlhan  
**Öğrenci Numarası:** [250541098]  

## Proje Amacı
C# Windows Forms kullanılarak geliştirilmiş, notları JSON formatında serileştirerek bilgisayarda kalıcı olarak saklayan ve seçili notları `.txt` dosyası olarak dışa aktarabilen masaüstü not defteri uygulamasıdır.

## Kullanılan Teknolojiler
* C# / .NET Windows Forms
* `System.IO` (Dosya okuma/yazma işlemleri)
* `System.Text.Json` (JSON Serileştirme ve Geri Yükleme)

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin.
2. `YMH219-NotepadApp.slnx` dosyasını Visual Studio ile açın.
3. `F5` tuşuna basarak veya **Başlat** butonuna tıklayarak uygulamayı çalıştırın.

## Temel Özellikler
* Yeni not ekleme, listeleme, düzenleme ve silme
* Her not için otomatik oluşturma ve son düzenleme tarihi kaydı
* `notlar.json` dosyası ile otomatik veri kalıcılığı
* Seçili notu `.txt` formatında dışa aktarma
* Eksik veya bozuk dosya durumları için `try-catch` hata yönetimi

## Ekran Görüntüleri
![Uygulama Ekranı 1](ekran1.png)
![Uygulama Ekranı 2](ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
* Şu an yalnızca düz metin içeriği desteklenmektedir; ilerleyen sürümlerde arama/filtreleme ve zengin metin biçimlendirme eklenebilir.
