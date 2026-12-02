# 🍎 MathGame - Eğitici Matematik Oyunu

Çocuklar için Unity ile geliştirilmiş 3D eğitici matematik oyunu. Oyuncu karakteri parkta dolaşarak yeşil ve kırmızı elmalar toplar; hedef, verilen matematik sorusunun doğru cevabını bulmaktır.

<!-- Buraya oyun GIF'i ekle -->
<!-- ![Oyun Görüntüsü](docs/gameplay.gif) -->

---

## 🎮 Oynanış

- **Yeşil elma** topla → sayı **1 artar** ➕  
- **Kırmızı elma** topla → sayı **1 azalır** ➖  
- Ekrandaki matematik sorusunun cevabını bul (örn. `3 + 5 = ?`)  
- Süre bitmeden doğru sayıya ulaşırsan **"Tebrikler!"** 🎉  
- Süre biterse veya elmalar tükenirse **"Tekrar Dene!"** 🔄

---

## 🕹️ Kontroller

| Tuş | Eylem |
|-----|-------|
| `W` / `↑` | İleri git |
| `S` / `↓` | Geri git |
| `A` / `←` | Sola dön |
| `D` / `→` | Sağa dön |
| `Space` | Zıpla |

---

## ✨ Özellikler

- 🎲 **Rastgele soru üretimi** — Her oyunda farklı toplama veya çıkarma sorusu
- ⏱️ **Süre sistemi** — 60 saniyelik geri sayım, son 10 saniyede uyarı sesi
- 🍏🍎 **Dinamik elma spawner** — Sorуya göre yeşil/kırmızı elma dengesi otomatik ayarlanır
- 🎵 **Ses efektleri** — Doğru cevap, yanlış cevap ve arka plan müziği
- 🏃 **Karakter animasyonu** — Idle, koşma ve zıplama animasyonları
- 📷 **Takip kamerası** — Karakteri yumuşak şekilde takip eden 3. şahıs kamera
- 🔄 **Yeniden başlatma** — "Yeniden Oyna" butonu ile anında yeni oyun

---

## 🛠️ Teknik Detaylar

| Özellik | Değer |
|---------|-------|
| Engine | Unity 2022.3.62f3 LTS |
| Dil | C# |
| Platform | Windows / Mac / Linux (PC) |
| UI | TextMesh Pro |
| Fizik | Rigidbody + MovePosition |

---

## 📁 Proje Yapısı

```
Assets/
├── Script/
│   ├── PlayerController.cs   # Karakter hareketi ve zıplama
│   ├── GameManager.cs        # Oyun mantığı, soru üretimi, UI
│   ├── Apple.cs              # Elma toplama sistemi
│   ├── AppleSpawner.cs       # Dinamik elma oluşturma
│   ├── CameraFollow.cs       # Takip kamerası
│   └── AudioManager.cs       # Ses yönetimi
├── Scenes/                   # Oyun sahnesi
├── Prefabs/                  # Elma prefab'ları
└── ...
```

---

## 🚀 Nasıl Çalıştırılır

1. [Unity Hub](https://unity.com/download) indir
2. Unity **2022.3.62f3 LTS** sürümünü yükle
3. Bu repoyu klonla:
   ```bash
   git clone https://github.com/Edanurmm/MathGame.git
   ```
4. Unity Hub'dan **"Add project from disk"** ile projeyi aç
5. `Assets/WOC/Scenes/` klasöründen sahneyi aç
6. ▶ **Play** butonuna bas, oyna!

---

## 👩‍💻 Geliştirici

**Edanur** — Bilgisayar Mühendisliği öğrencisi  
Ders projesi olarak geliştirilmiştir.
