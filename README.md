# OpenCV ile Yüz Algılama ve Etiketleme

> YMH219 — Nesne Tabanlı Programlama Uygulama Ödevi

## 📖 Proje Açıklaması

C# ve Windows Forms kullanılarak geliştirilen görüntü işleme uygulamasıdır. Kamera veya bilgisayardan seçilen fotoğraflar üzerindeki yüzleri algılar, dikdörtgen ile işaretler ve yerel örneklerin etiketlenmesini sağlar.

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Programlama dili |
| .NET | Uygulama altyapısı |
| Windows Forms | Kullanıcı arayüzü |
| OpenCvSharp4 | Görüntü işleme |
| OpenCvSharp4.runtime.win | Windows desteği |
| OpenCvSharp4.Extensions | Görüntü dönüşümleri |
| Haar Cascade | Yüz algılama |
| Visual Studio | Geliştirme ortamı |

## ✨ Uygulamanın Özellikleri

- XML model dosyası yükleme
- Kamera başlatma ve durdurma
- Bilgisayardan fotoğraf seçme
- Yüzleri yeşil dikdörtgen ile işaretleme
- Algılanan yüz sayısını gösterme
- Yerel örnekleri etiketleme
- İşlem durumunu gösterme
- Kamera ve model dosyası hatalarını kontrol etme

## 🚀 Kurulum ve Çalıştırma

1. GitHub üzerinden projeyi indirin.
2. Çözüm dosyasını Visual Studio ile açın.
3. Gerekli NuGet paketlerini geri yükleyin.
4. Aşağıdaki bağlantıdan XML modelini indirin.

https://github.com/opencv/opencv/blob/4.x/data/haarcascades/haarcascade_frontalface_default.xml

5. F5 tuşuna basarak uygulamayı çalıştırın.
6. Model Seç butonuyla XML dosyasını seçin.
7. Kamera Başlat veya Görüntü Seç butonunu kullanın.
8. Örnek etiketi girerek Etiket Ekle butonuna basın.

## 📸 Ekran Görüntüleri

### Yüz Algılama

![Yüz Algılama](YMH219-FaceRecognition/screenshots/tek-yuz.png)

### Örnek Etiketleme

![Etiketleme](YMH219-FaceRecognition/screenshots/etiketleme.png)

## 📌 Bilinen Sınırlamalar

- Uygulama otomatik kimlik tanıma yerine manuel etiketleme sunar.
- Algılama başarısı ışık ve görüntü kalitesine bağlıdır.
- Bazı görüntülerde yanlış yüz algılamaları oluşabilir.
- XML model dosyasının yüklenmesi gereklidir.
- Testlerde yapay zekâ ile oluşturulmuş örnek fotoğraflar kullanılmıştır.

## 👩‍💻 Öğrenci Bilgileri

| Bilgi | Açıklama |
|---|---|
| Ad Soyad | CEMİLE AKAY |
| Öğrenci No | 250541099 |
| Ders | YMH219 - Nesne Tabanlı Programlama |
