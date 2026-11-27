# 🐤 YMH219 - Flappy Bird

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)

Nesne Tabanlı Programlama (YMH 219) dersi için Windows Forms ile yazılmış Flappy Bird benzeri bir masaüstü oyunu.
Kuş klavye ile zıplar, yer çekimiyle düşer; sağdan gelen borulara veya zemine çarpınca oyun biter.

<p align="center">
  <img src="screenshots/02_oyun.png" width="640" alt="Oyun ekranı">
</p>

## 📸 Ekran Görüntüleri

| Başlangıç | Oyun | Game Over |
|:---:|:---:|:---:|
| ![Başlangıç](screenshots/01_baslangic.png) | ![Oyun](screenshots/02_oyun.png) | ![Game Over](screenshots/03_game_over.png) |

## ✨ Özellikler

- **SPACE / ↑ / W** ile zıplama, yer çekimiyle düşme
- Sağdan sola akan **3 boru engeli**; ekrandan çıkan boru rastgele boşlukla yeniden sağa yerleşir
- Boruya veya zemine çarpınca oyun durur, **Game Over** paneli çıkar
- Her geçilen boru **+1 skor**
- **Yeni Oyun** butonu ve **R / Enter** ile yeniden başlatma
- Her 5 puanda **seviye ve hız artar**
- **Kolay / Normal / Zor** zorluk seçimi (boşluk genişliği ve başlangıç hızı değişir)
- **En yüksek skor** `highscore.txt` dosyasında saklanır
- Çift tamponlu (double buffered) çizim ile titremesiz görüntü

## 🧱 Sınıf Tasarımı

| Sınıf | Görevi |
|---|---|
| `Bird` | Kuşun konumu, hızı, yer çekimi ve zıplama gücü (`Flap()`, `Update()`) |
| `Pipe` | Üst/alt boru dikdörtgenleri, hareket, yeniden konumlanma, çarpışma kontrolü |
| `Game` | Oyun durumu (`Ready / Running / GameOver`), skor, seviye, hız, zorluk ve oyun döngüsü (`Tick()`) |
| `HighScoreStore` | En yüksek skoru dosyaya yazar/okur |
| `GamePanel` | Titremeyi önleyen double-buffered `Panel` |
| `MainForm` | Klavye olayları (`KeyDown`), `Timer` ile döngü ve `Paint` ile çizim |

Form sadece **çizim ve olaylarla** ilgilenir; oyunun kuralları `Game` sınıfındadır.
Skor değişince ve oyun bitince `Game` sınıfı `ScoreChanged` / `GameEnded` olaylarını tetikler.

## 🛠️ Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms (`Timer`, `Panel`, `KeyDown`, GDI+ çizim)
- Harici NuGet paketi yok

## ▶️ Kurulum ve Çalıştırma

**Visual Studio ile**
1. Depoyu klonlayın: `git clone https://github.com/AkinAgacbacak/YMH219-FlappyBird.git`
2. `FlappyBird.slnx` dosyasını Visual Studio 2022 (17.13+) / 2026 ile açın.
3. `F5` ile çalıştırın.

**Komut satırı ile**
```bash
cd YMH219-FlappyBird
dotnet run --project FlappyBird
```

## 📁 Proje Yapısı

```
YMH219-FlappyBird/
├── FlappyBird.slnx
├── FlappyBird/
│   ├── Bird.cs
│   ├── Pipe.cs
│   ├── Game.cs
│   ├── HighScoreStore.cs
│   ├── GamePanel.cs
│   ├── MainForm.cs / MainForm.Designer.cs
│   └── Program.cs
└── screenshots/
```

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları

- Ses efekti yok.
- Grafikler resim dosyası yerine GDI+ ile çizilen basit şekillerdir.
- Oyun alanı 480x620 sabit koordinatlarla hesaplanır; yüksek DPI ekranlarda çizim ölçeklenir.

## 👤 Öğrenci

- **Ad Soyad:** Akın Ağaçbacak
- **Öğrenci No:** 250542018
- **Ders:** YMH 219 - Nesne Tabanlı Programlama
