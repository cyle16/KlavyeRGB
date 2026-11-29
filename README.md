# Klavye RGB Stüdyo

[![Sürüm](https://img.shields.io/github/v/release/cyle16/KlavyeRGB?label=s%C3%BCr%C3%BCm)](https://github.com/cyle16/KlavyeRGB/releases/latest)
[![Sürüm tarihi](https://img.shields.io/github/release-date/cyle16/KlavyeRGB?label=s%C3%BCr%C3%BCm%20tarihi)](https://github.com/cyle16/KlavyeRGB/releases/latest)
[![Platform: Windows 10 | 11 (x64)](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011%20(x64)-0078D6)](#kurulum)
[![Dil: Türkçe | English](https://img.shields.io/badge/dil-T%C3%BCrk%C3%A7e%20%7C%20English-2EA44F)](README.en.md)
[![Lisans: MIT](https://img.shields.io/github/license/cyle16/KlavyeRGB?label=lisans)](LICENSE)
[![İndirme](https://img.shields.io/github/downloads/cyle16/KlavyeRGB/total?label=indirme)](https://github.com/cyle16/KlavyeRGB/releases)

[![Yıldız](https://img.shields.io/github/stars/cyle16/KlavyeRGB?style=flat&label=y%C4%B1ld%C4%B1z)](https://github.com/cyle16/KlavyeRGB/stargazers)
[![Açık issue](https://img.shields.io/github/issues-raw/cyle16/KlavyeRGB?label=a%C3%A7%C4%B1k%20issue)](https://github.com/cyle16/KlavyeRGB/issues)
[![Açık PR](https://img.shields.io/github/issues-pr-raw/cyle16/KlavyeRGB?label=a%C3%A7%C4%B1k%20PR)](https://github.com/cyle16/KlavyeRGB/pulls)
[![Katkıda bulunanlar](https://img.shields.io/github/contributors/cyle16/KlavyeRGB?label=katk%C4%B1da%20bulunanlar)](https://github.com/cyle16/KlavyeRGB/graphs/contributors)
[![Son commit](https://img.shields.io/github/last-commit/cyle16/KlavyeRGB?label=son%20commit)](https://github.com/cyle16/KlavyeRGB/commits/main)
[![Kod dili: C# (.NET Framework 4)](https://img.shields.io/badge/kod%20dili-C%23%20(.NET%20Framework%204)-178600)](CONTRIBUTING.md#geliştirme-ortamı)
[![Kod boyutu](https://img.shields.io/github/languages/code-size/cyle16/KlavyeRGB?label=kod%20boyutu)](https://github.com/cyle16/KlavyeRGB/tree/main/src)

🇹🇷 Türkçe | [🇬🇧 English](README.en.md)

Clevo tabanlı laptoplar (Monster Abra, bazı Monster Tulpar modelleri ve aynı Clevo altyapısını kullanan diğer markalar) için **klavye RGB efekt programı**.

Laptopunun kendi yazılımında yalnızca sabit renk varsa, bu program klavyene 18 efekt kazandırır.

**[⬇ İndir (kurulum dosyası)](https://github.com/cyle16/KlavyeRGB/releases/latest)**

![Klavye RGB Stüdyo ekran görüntüsü](docs/ekran-tr.png)

> ⚠️ Bu program **resmi bir Monster veya Clevo uygulaması değildir** ve bu şirketlerle bir bağlantısı yoktur. Kullanım kendi sorumluluğundadır.
>
> 🌐 Program ve kurulum **Türkçe ve İngilizce** kullanılabilir. İlk açılışta Windows'un diline göre seçilir; istediğin zaman sağ üstteki 🌐 düğmesiyle değiştirebilirsin.

## Efektler

| Grup | Efektler |
|---|---|
| Renk akışı | Gökkuşağı, Sıralı Gökkuşağı, Renk Geçişi (kendi 4 rengin), Rastgele |
| Seçtiğin renkle | Sabit Renk, Nefes, Yanıp Sönme, Kalp Atışı, Tempo |
| Hareketli | Dans (disko), Flaş, Ateş, Polis |
| Tuşlara tepki | Yazarken Parla, Tuş Gökkuşağı, Tuş Gökkuşağı Parla |
| Sisteme tepki | CPU Yükü (yeşil → kırmızı), Ekran Rengi (ekrandaki baskın rengi yansıtır) |

Ayrıca: Türkçe / İngilizce arayüz, parlaklık ve hız ayarı, sistem tepsisi menüsü, Windows ile başlatma, uykudan uyanınca ayarları yeniden uygulama ve **3 bölgeli klavye** desteği (sol/orta/sağ bölgesi olan modellerde gökkuşağı bölgeler arasında akar).

## Kurulum

1. [Releases](../../releases) sayfasından `KlavyeRGB-Kurulum-x.y.z.exe` dosyasını indir.
2. Çalıştır ve **Kur**'a bas. Yönetici izni gerekmez. Masaüstü ve Başlat menüsü kısayolları otomatik oluşturulur.
3. Windows "bilinmeyen yayımcı" (SmartScreen) uyarısı verirse **Ek bilgi → Yine de çalıştır** de. Program imzalı olmadığı için bu uyarı normaldir.

Kaldırmak için: **Ayarlar → Uygulamalar → Yüklü uygulamalar → Klavye RGB Stüdyo → Kaldır**.

Kurulum istemiyorsan `KlavyeRGB-x.y.z.zip` dosyasını indirip içindeki `KlavyeRGB.exe`'yi doğrudan çalıştırabilirsin (taşınabilir sürüm).

Sessiz kurulum: `KlavyeRGB-Kurulum-x.y.z.exe /silent`

**Gereksinimler:** Windows 10/11 (64 bit). Laptopun **Clevo Control Center** ve klavye sürücülerinin kurulu olması gerekir; Monster laptoplarda bunlar fabrikadan kurulu gelir. Program, laptopta zaten bulunan `InsydeDCHU.dll` sürücü kütüphanesini kendisi bulur. Bu dosya Clevo'ya aittir ve programla birlikte **dağıtılmaz**.

## Desteklenen laptoplar

| Durum | Model |
|---|---|
| ✅ Test edildi | Monster Abra A5 V17.2 (tek bölge) |
| 🟡 Büyük ihtimalle çalışır | Clevo Control Center kullanan diğer Abra / Tulpar modelleri |
| 🟡 Deneysel | 3 bölgeli Clevo klavyeler ("3 bölgeli klavye" seçeneğiyle) |
| ❌ Desteklenmiyor (şimdilik) | Tuş başına RGB (ITE denetleyicili) klavyeler, Tongfang/Uniwill tabanlı modeller |

Laptopunda çalışmıyorsa programdaki **Tanılama raporu** düğmesine bas (program açılmıyorsa açılışta çıkan soruya "Evet" de). Masaüstüne kaydedilen `KlavyeRGB-tanilama.txt` dosyasını bir *issue* açarak paylaş. Raporda kişisel bilgi yoktur, sadece laptop modeli ve donanım kimlikleri bulunur.

## Sık sorulanlar

**Her tuşu ayrı renkte yakabilir miyim?**
Sadece klavyen tuş başına RGB destekliyorsa. Çoğu Abra modelinde klavye tek bölgelidir, yani tüm tuşlar aynı rengi paylaşır. Bu donanım sınırıdır.

**Efektler program kapalıyken de çalışır mı?**
Hayır. Efektler program tarafından üretilir. Program kapanınca klavye son rengini korur. "Kapatınca tepside çalış" ve "Windows ile başlat" seçenekleriyle arka planda çalışmasını sağlayabilirsin.

**Antivirüs uyarı verdi.**
"Yazarken" efektleri tuş basışlarını algılamak için bir klavye kancası kullanır. Program sadece *bir tuşa basıldığını* öğrenir; hangi tuşa basıldığını okumaz ve hiçbir şey kaydetmez. Kanca yalnızca bu efektler seçiliyken etkindir. Kaynak kodunun tamamı `src/KlavyeRGB.cs` dosyasındadır.

**Clevo'nun kendi "LED Keyboard Setting" uygulamasıyla birlikte kullanabilir miyim?**
İkisi aynı anda çalışırsa birbirinin ayarını ezer. Bu programı kullanırken diğerini kapalı tut.

**Ayarlar nerede saklanıyor?**
`%APPDATA%\KlavyeRGB\ayarlar.ini`

## Derleme

Ek araç gerekmez, Windows ile gelen .NET Framework derleyicisi kullanılır:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

Çıktı: `build\KlavyeRGB.exe`, dağıtım için ise `dist\KlavyeRGB-Kurulum-x.y.z.exe` (kurulum) ve `dist\KlavyeRGB-x.y.z.zip` (taşınabilir).

## Teknik not

Klavye, Clevo DCHU arayüzündeki 103 numaralı komutla kontrol edilir. Komut 4 bayt alır: `[G, R, B, 0xF0]` (renk; 3 bölgeli klavyelerde 0xF1/0xF2 orta/sağ bölge) ve `[parlaklık 0-255, 0, 0, 0xF4]` (parlaklık). Klavyenin kendi donanım efektleri test edilen modelde çalışmadığı için tüm efektler yazılımla, saniyede ~30 kare olarak üretilir.

## Katkıda bulunmak

Laptopunda test etmek, hata bildirmek ya da kod göndermek için [CONTRIBUTING.md](CONTRIBUTING.md) dosyasına bak.

## Değişiklik geçmişi

Her sürümde nelerin değiştiğini [CHANGELOG.md](CHANGELOG.md) dosyasında bulabilirsin.

## Lisans

MIT. Ayrıntılar için `LICENSE` dosyasına bak.
