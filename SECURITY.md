# Güvenlik politikası / Security Policy

🇹🇷 Türkçe | [🇬🇧 English](#english)

## Desteklenen sürümler

Güvenlik düzeltmeleri yalnızca en son sürüme yapılır.

| Sürüm | Destekleniyor |
|---|---|
| 1.1.x | ✅ |
| 1.0.x | ❌ (1.1'e güncelle) |

## Güvenlik açığı bildirme

**Güvenlik açıklarını herkese açık issue olarak bildirme.** Bunun yerine gizli bildirim kullan:

1. Deponun [**Security**](https://github.com/cyle16/KlavyeRGB/security) sekmesine git.
2. **Report a vulnerability** (Güvenlik açığı bildir) düğmesine bas.
3. Açığı, nasıl tekrarlanacağını ve olası etkisini anlat.

Bu bildirimi yalnızca proje sahibi görür. Bildirimin birkaç gün içinde yanıtlanmaya çalışılır. Açık doğrulanırsa düzeltme yeni bir sürümle yayınlanır, istersen bildirdiğin için adın değişiklik geçmişinde anılır.

## Kapsam

Bu programın güvenliğini ilgilendiren konular, örneğin:
- Programın ya da kurulumun beklenmeyen kod çalıştırmasına yol açan durumlar
- Klavye kancasının tuş basışı dışında bilgi sızdırması
- Kurulumun kullanıcı klasörü dışına yazması ya da yetki yükseltmesi
- Tanılama raporunun kişisel bilgi içermesi

**Kapsam dışı:**
- Clevo'nun `InsydeDCHU.dll` kütüphanesindeki ya da laptop sürücülerindeki açıklar. Bunları laptop üreticisine bildir.
- Programın imzasız olmasından kaynaklanan SmartScreen / antivirüs uyarıları (bilinen durum, README'de açıklanıyor).
- Bilgisayarda zaten yönetici ya da kullanıcı yetkisiyle kod çalıştırabilen birinin yapabilecekleri.

## Güvenlikle ilgili bilinmesi gerekenler

- Program **internete bağlanmaz**, veri toplamaz ve hiçbir yere bir şey göndermez.
- "Yazarken" efektleri yalnızca **bir tuşa basıldığı** bilgisini kullanır; hangi tuşa basıldığını okumaz, saklamaz. Klavye kancası yalnızca bu efektler seçiliyken etkindir.
- Program yönetici izni istemez ve kullanıcı klasörüne (`%LOCALAPPDATA%\Programs`) kurulur.
- Program `InsydeDCHU.dll` dosyasını önce **kendi klasöründe**, sonra Clevo sürücü klasöründe arar. Programı başkalarının yazabildiği bir klasöre koyma.
- Dosyaları yalnızca bu deponun [Releases](https://github.com/cyle16/KlavyeRGB/releases) sayfasından indir. Başka sitelerdeki kopyalar değiştirilmiş olabilir.

---

<a id="english"></a>

[🇹🇷 Türkçe](#güvenlik-politikası--security-policy) | 🇬🇧 English

## Supported versions

Security fixes are only made to the latest version.

| Version | Supported |
|---|---|
| 1.1.x | ✅ |
| 1.0.x | ❌ (update to 1.1) |

## Reporting a vulnerability

**Please don't report security vulnerabilities as public issues.** Use private reporting instead:

1. Go to the repository's [**Security**](https://github.com/cyle16/KlavyeRGB/security) tab.
2. Click **Report a vulnerability**.
3. Describe the issue, how to reproduce it, and its possible impact.

Only the project owner can see the report. We aim to reply within a few days. If the issue is confirmed, the fix will ship in a new release, and if you like, you'll be credited in the changelog.

## Scope

Issues that affect the security of this app, for example:
- Anything that makes the app or the installer run unexpected code
- The keyboard hook leaking any information beyond "a key was pressed"
- The installer writing outside the user's folder or elevating privileges
- The diagnostic report containing personal information

**Out of scope:**
- Vulnerabilities in Clevo's `InsydeDCHU.dll` or the laptop drivers. Report those to the laptop manufacturer.
- SmartScreen / antivirus warnings caused by the app being unsigned (known, explained in the README).
- Anything that requires someone who can already run code on the computer as an administrator or as the user.

## Security notes

- The app **never connects to the internet**, collects no data and sends nothing anywhere.
- The typing effects only use the fact that **a key was pressed**; they never read or store which key. The keyboard hook is active only while one of those effects is selected.
- The app never asks for administrator rights and installs to the user's folder (`%LOCALAPPDATA%\Programs`).
- The app looks for `InsydeDCHU.dll` **in its own folder first**, then in the Clevo driver folder. Don't put the app in a folder that other people can write to.
- Only download files from this repository's [Releases](https://github.com/cyle16/KlavyeRGB/releases) page. Copies on other sites may have been modified.
