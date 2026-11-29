# Değişiklik geçmişi / Changelog

🇹🇷 Türkçe | [🇬🇧 English](#english)

Bu dosya [Keep a Changelog](https://keepachangelog.com/tr-TR/1.1.0/) biçimini ve [Anlamsal Sürümleme](https://semver.org/lang/tr/) kurallarını izler.

## [1.1.0] - 2026-11-29

### Eklendi
- İngilizce arayüz. Program ve kurulum artık Türkçe ve İngilizce kullanılabiliyor. Dil ilk açılışta Windows diline göre seçiliyor; sağ üstteki 🌐 düğmesiyle istediğin zaman değiştirebilirsin.
- Kurulum programı, dili programın kayıtlı ayarına göre seçiyor.

### Değişti
- Tanılama raporu artık her dilde aynı (İngilizce) biçimde yazılıyor.
- Hakkında penceresine telif bilgisi ve proje bağlantısı eklendi.

### Düzeltildi
- Kurulum, güncelleme sırasında "Windows ile başlat" kutusunu hep işaretsiz getiriyordu; fark edilmezse otomatik başlatma kapanıyordu. Kutu artık mevcut ayara göre geliyor ve sessiz kurulum da tercihi koruyor. (Kurulum dosyası 29.11.2026 16:10'da yenilendi.)

## [1.0.0] - 2026-11-29

İlk sürüm.

### Eklendi
- 18 yazılım efekti: Sabit Renk, Gökkuşağı, Sıralı Gökkuşağı, Nefes, Renk Geçişi, Yanıp Sönme, Kalp Atışı, Rastgele, Dans, Flaş, Tempo, Yazarken Parla, Tuş Gökkuşağı, Tuş Gökkuşağı Parla, CPU Yükü, Ekran Rengi, Ateş, Polis.
- Renk seçimi, 12 hazır renk, 4 renkli geçiş paleti, parlaklık (0–255) ve hız ayarı.
- Sistem tepsisi menüsü, "Kapatınca tepside çalış" ve "Windows ile başlat" seçenekleri.
- Uykudan uyanınca ayarların yeniden uygulanması.
- 3 bölgeli Clevo klavyeler için deneysel destek.
- Laptop modelinin otomatik algılanması.
- Desteklenmeyen laptoplar için tanılama raporu.
- Clevo `InsydeDCHU.dll` kütüphanesinin otomatik bulunması (sürücü klasörü, Control Center, Microsoft Store paketi). Dosya programla dağıtılmıyor.
- Tek tıkla kurulum (yönetici izni gerekmez), masaüstü ve Başlat menüsü kısayolları, Windows "Uygulamalar" listesinden kaldırma, sessiz kurulum (`/silent`).
- Taşınabilir zip sürümü.

---

<a id="english"></a>

[🇹🇷 Türkçe](#değişiklik-geçmişi--changelog) | 🇬🇧 English

This file follows the [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format and [Semantic Versioning](https://semver.org/).

## [1.1.0] - 2026-11-29

### Added
- English interface. The app and the installer are now available in English and Turkish. The language follows your Windows language on first launch; switch any time with the 🌐 button in the top corner.
- The installer picks its language from the app's saved setting.

### Changed
- The diagnostic report is now always written in English.
- The About dialog now shows the copyright and the project link.

### Fixed
- During an update, the installer always showed the "Start with Windows" box unchecked, which turned autostart off if you didn't notice. The box now reflects your current setting, and silent installs keep it too. (The installer file was replaced on 2026-11-29 at 16:10 UTC+3.)

## [1.0.0] - 2026-11-29

First release.

### Added
- 18 software effects: Static, Rainbow, Stepped Rainbow, Breathing, Color Fade, Blink, Heartbeat, Random, Dance, Flash, Tempo, Typing Glow, Key Rainbow, Key Rainbow Glow, CPU Load, Screen Color, Fire, Police.
- Color picker, 12 preset colors, a 4-color fade palette, brightness (0–255) and speed controls.
- System tray menu, "Keep running in tray when closed" and "Start with Windows" options.
- Settings re-applied after waking from sleep.
- Experimental support for 3-zone Clevo keyboards.
- Automatic laptop model detection.
- Diagnostic report for unsupported laptops.
- Automatic discovery of Clevo's `InsydeDCHU.dll` (driver folder, Control Center, Microsoft Store package). The file is not distributed with the app.
- One-click installer (no administrator rights needed), desktop and Start menu shortcuts, uninstall from Windows "Apps", silent install (`/silent`).
- Portable zip version.

[1.1.0]: https://github.com/cyle16/KlavyeRGB/releases/tag/v1.1.0
[1.0.0]: https://github.com/cyle16/KlavyeRGB/releases/tag/v1.0.0
