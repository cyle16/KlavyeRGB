# Katkı rehberi / Contributing

🇹🇷 Türkçe | [🇬🇧 English](#english)

Klavye RGB Stüdyo'ya katkıda bulunmak istediğin için teşekkürler! Kod yazmasan da çok işe yarar katkılar var: yeni bir laptopta test etmek, hata bildirmek, efekt önermek.

Katılan herkesin [davranış kurallarına](CODE_OF_CONDUCT.md) uymasını bekliyoruz.

## Kod yazmadan katkı

- **Laptopunda dene ve sonucu bildir.** Bu, projeye en çok yarayan katkı. Program çalıştıysa da çalışmadıysa da [**Laptopumda çalışmıyor**](../../issues/new/choose) şablonuyla issue açıp tanılama raporunu ekle. Çalıştıysa başlığa "çalışıyor" yaz; modelin desteklenenler listesine eklenir.
- **Hata bildir:** [Hata bildirimi](../../issues/new/choose) şablonunu kullan. Hatanın nasıl tekrarlandığını adım adım yaz.
- **Öneri yap:** Yeni efekt ya da özellik fikrin varsa [Öneri](../../issues/new/choose) şablonunu kullan.

Issue açmadan önce aynı konuda açık bir issue olup olmadığına bak.

## Geliştirme ortamı

Ek araç gerekmez. Windows 10/11 ile gelen .NET Framework 4 derleyicisi (`csc.exe`) yeterli.

```powershell
git clone https://github.com/cyle16/KlavyeRGB.git
cd KlavyeRGB
powershell -ExecutionPolicy Bypass -File build.ps1
```

Çıktılar:
- `build\KlavyeRGB.exe`: program (doğrudan çalıştırılabilir)
- `dist\KlavyeRGB-Kurulum-x.y.z.exe` ve `dist\KlavyeRGB-x.y.z.zip`: dağıtım paketleri

Programı test etmek için Clevo tabanlı bir laptop gerekir. Diğer bilgisayarlarda program açılışta "InsydeDCHU.dll bulunamadı" der; arayüz değişikliklerini yine de derleyerek kontrol edebilirsin.

## Kod yapısı

| Dosya | İçerik |
|---|---|
| `src/KlavyeRGB.cs` | Programın tamamı: `Kb` (donanım erişimi), `Engine` (efekt motoru), `FxInfo` (efekt adları ve açıklamaları), `Settings`, `MainForm` (arayüz), `SysInfo` (tanılama raporu), `L` (dil) |
| `src/Setup.cs` | Kurulum ve kaldırma programı. `KlavyeRGB.exe` derleme sırasında bunun içine gömülür. |
| `build.ps1` | Derleme ve paketleme betiği |
| `.github/ISSUE_TEMPLATE/` | Issue şablonları |

### Yeni efekt eklemek
1. `Fx` enum'una efekti ekle (sona eklemek, kullanıcıların kayıtlı efekt seçimini bozmaz).
2. `FxInfo` içinde `NamesTr`, `NamesEn`, `HintsTr` ve `HintsEn` dizilerine **aynı sıraya** birer satır ekle.
3. `Engine.Compute` içinde efektin rengini hesaplayan `case`'i yaz. Zamanı `t` (hız ayarıyla ölçeklenmiş saniye) üzerinden hesapla.
4. Seçilen rengi kullanıyorsa `FxInfo.UsesBaseColor`'a, tuş basışlarına tepki veriyorsa `FxInfo.UsesKeys`'e ekle. 3 bölgeli klavyelerde bölgeler arasında akması gerekiyorsa `Engine.ZoneShift`'e ekle.

## Kurallar

- **`InsydeDCHU.dll` dosyasını asla depoya ekleme.** Bu dosya Clevo'ya aittir. Program onu kullanıcının sisteminden bulur. `.gitignore` bunu engeller; yine de dikkat et.
- **C# 5 kullan.** Derleyici Windows'la gelen eski `csc.exe`. `$"..."` (string interpolation), `?.`, `nameof`, `=>` ile tanımlanan üyeler ve `out var` derlenmez.
- **Her metin iki dilde olmalı.** Kullanıcının gördüğü her yazıyı `L.T("Türkçe", "English")` ile yaz. Tanılama raporu her zaman İngilizcedir.
- **Donanıma yalnızca test edilmiş komutları gönder.** Klavyeye yeni bir DCHU komutu ekliyorsan önce gerçek bir laptopta dene ve PR'da hangi modelde denediğini yaz. Yanlış komutlar klavye ışığını kapatabilir.
- **Kişisel veri toplama.** Program internete bağlanmaz, tuşları okumaz ve kaydetmez. Bu böyle kalmalı.
- Kodun mevcut stilini koru: 4 boşluk girinti, kısa ve açıklayıcı yorumlar.

## Pull request süreci

1. Depoyu fork'la ve değişikliğin için yeni bir dal aç (`git checkout -b efekt-yildiz`).
2. Değişikliği yap ve `build.ps1` ile hatasız derlendiğini kontrol et.
3. Mümkünse Clevo tabanlı bir laptopta dene.
4. Kullanıcının fark edeceği bir değişiklikse `CHANGELOG.md` dosyasına iki satır ekle: Türkçe bölümde `[Yayınlanmamış]`, İngilizce bölümde `[Unreleased]` başlığının altına. Başlık yoksa oluştur.
5. PR aç ve şablondaki soruları doldur.

Sürüm numarasını PR'da değiştirme; yeni sürüm çıkarılırken güncellenir.

## Sürüm çıkarma (proje sahibi için)

1. Sürüm numarasını üç yerde güncelle: `src/KlavyeRGB.cs` (`AppInfo.Version` ve `Assembly*Version`), `src/Setup.cs` (`Info.Version` ve `Assembly*Version`), `build.ps1` (`$version`).
2. `CHANGELOG.md` dosyasında `[Yayınlanmamış]` ve `[Unreleased]` başlıklarını yeni sürüm numarası ve tarihle değiştir.
3. `build.ps1` ile derle, commit'le ve gönder.
4. `dist\` klasöründeki kurulum dosyası ve zip ile GitHub'da yeni bir Release oluştur.

---

<a id="english"></a>

[🇹🇷 Türkçe](#katkı-rehberi--contributing) | 🇬🇧 English

Thanks for wanting to contribute to Klavye RGB Stüdyo! Even without writing code, there's plenty you can do: test on a new laptop, report bugs, suggest effects.

Everyone taking part is expected to follow the [Code of Conduct](CODE_OF_CONDUCT.md#english).

## Contributing without code

- **Try it on your laptop and report the result.** This is the most valuable contribution. Whether it works or not, open an issue with the [**Doesn't work on my laptop**](../../issues/new/choose) template and attach the diagnostic report. If it works, put "works" in the title and your model will be added to the supported list.
- **Report a bug** with the [Bug report](../../issues/new/choose) template. Describe step by step how to reproduce it.
- **Suggest something** with the [Feature request](../../issues/new/choose) template.

Before opening an issue, check whether there's already an open one on the same topic.

## Development setup

No extra tools are needed. The .NET Framework 4 compiler (`csc.exe`) that ships with Windows 10/11 is enough.

```powershell
git clone https://github.com/cyle16/KlavyeRGB.git
cd KlavyeRGB
powershell -ExecutionPolicy Bypass -File build.ps1
```

Outputs:
- `build\KlavyeRGB.exe`: the app (runs directly)
- `dist\KlavyeRGB-Kurulum-x.y.z.exe` and `dist\KlavyeRGB-x.y.z.zip`: distribution packages

Testing the app requires a Clevo-based laptop. On other computers the app reports "InsydeDCHU.dll not found" at startup; you can still build to check UI changes.

## Code layout

| File | Contents |
|---|---|
| `src/KlavyeRGB.cs` | The whole app: `Kb` (hardware access), `Engine` (effect engine), `FxInfo` (effect names and descriptions), `Settings`, `MainForm` (UI), `SysInfo` (diagnostic report), `L` (language) |
| `src/Setup.cs` | Installer and uninstaller. `KlavyeRGB.exe` is embedded into it at build time. |
| `build.ps1` | Build and packaging script |
| `.github/ISSUE_TEMPLATE/` | Issue templates |

### Adding a new effect
1. Add the effect to the `Fx` enum (adding it at the end keeps users' saved effect selection intact).
2. Add one entry, **in the same position**, to the `NamesTr`, `NamesEn`, `HintsTr` and `HintsEn` arrays in `FxInfo`.
3. Write the `case` that computes the effect's color in `Engine.Compute`. Base the timing on `t` (seconds, scaled by the speed setting).
4. If it uses the chosen color, add it to `FxInfo.UsesBaseColor`; if it reacts to key presses, add it to `FxInfo.UsesKeys`. If it should flow across zones on 3-zone keyboards, add it to `Engine.ZoneShift`.

## Rules

- **Never commit `InsydeDCHU.dll`.** That file belongs to Clevo. The app finds it on the user's system. `.gitignore` blocks it, but stay careful.
- **Use C# 5.** The compiler is the older `csc.exe` that ships with Windows. `$"..."` (string interpolation), `?.`, `nameof`, `=>`-bodied members and `out var` won't compile.
- **Every string must exist in both languages.** Write all user-facing text as `L.T("Türkçe", "English")`. The diagnostic report is always in English.
- **Only send tested commands to the hardware.** If you add a new DCHU command, try it on a real laptop first and state the model you tested on in the PR. Wrong commands can turn the keyboard lighting off.
- **No personal data collection.** The app never connects to the internet and never reads or records keys. It must stay that way.
- Keep the existing code style: 4-space indentation, short and clear comments.

## Pull request process

1. Fork the repository and create a branch for your change (`git checkout -b star-effect`).
2. Make your change and check that it builds cleanly with `build.ps1`.
3. If possible, test it on a Clevo-based laptop.
4. If users will notice the change, add two lines to `CHANGELOG.md`: one under `[Yayınlanmamış]` in the Turkish section and one under `[Unreleased]` in the English section. Create the headings if they don't exist.
5. Open a PR and fill in the template.

Don't change the version number in a PR; it's updated when a release is made.

## Making a release (for the maintainer)

1. Update the version in three places: `src/KlavyeRGB.cs` (`AppInfo.Version` and `Assembly*Version`), `src/Setup.cs` (`Info.Version` and `Assembly*Version`), `build.ps1` (`$version`).
2. In `CHANGELOG.md`, replace the `[Yayınlanmamış]` / `[Unreleased]` section with the new version number and date.
3. Build with `build.ps1`, commit and push.
4. Create a new GitHub Release with the installer and zip from `dist\`.
