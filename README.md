# YMH219-FlappyBird

Windows Forms ile geliştirilmiş Flappy Bird benzeri bir masaüstü oyunudur. Oyuncu klavyedeki SPACE tuşuyla kuşu zıplatır, yer çekimiyle aşağı inen kuş sağdan sola hareket eden borulardan geçmeye çalışır.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms (Timer ile oyun döngüsü, KeyDown olayı, GDI+ ile çizim)
- Nesne tabanlı tasarım (`Kus` ve `Engel` sınıfları)
- Visual Studio, Git ve GitHub

Ek bir NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/amr-mohammed-dev/YMH219-FlappyBird.git`
2. `YMH219-FlappyBird.slnx` dosyasını Visual Studio ile açın.
3. **Start (▶)** düğmesine basarak çalıştırın.
4. SPACE ile oyunu başlatın ve kuşu zıplatın.

## Kontroller

- **SPACE:** Kuşu zıplatır (ilk basış oyunu başlatır)
- **R** veya **Yeniden Başlat** düğmesi: Yeni oyun

## Temel Özellikler

- Kuşun yer çekimiyle düşmesi ve klavye ile yukarı zıplaması
- Sağdan sola hareket eden üç engel; ekran dışına çıkan engelin yeniden konumlandırılması
- Engel veya zemine çarpınca oyunun durması ve Game Over bilgisinin gösterilmesi
- Her geçilen engelde skorun artması, 5 skorda bir hızın artması
- En yüksek skorun oturum boyunca gösterilmesi
- Yeni Oyun / Yeniden Başlat işlevi

## Ekran Görüntüleri

![Oyun ekranı](screenshot1.png)

![Game Over](screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- En yüksek skor dosyada saklanmaz, yalnızca uygulama açıkken tutulur.
- Ses efekti ve zorluk seviyeleri yoktur.

## Öğrenci Bilgileri

**Ad Soyad:** Amr Mohammed

**Öğrenci Numarası:** 240541612
