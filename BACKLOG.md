# BACKLOG

## Devam Edenler

- **Geri Dönüşüm projesinin teslimi.** Kod hazır; Windows'ta deneme, ekran görüntüleri, video ve `.rar` kaldı. Kontrol listesi: `GeriDonusumToplamaVeTakipSistemi/OKUBENI.txt`.

## Ertelenenler

- **2026-12-29 — Ekranların Windows'ta denenmesi.** Neden: WinForms macOS'ta açılmıyor. Nerede: `Proje/RecyclingTracker.App/Forms`. Nasıl: `CalisanProgram/GeriDonusumTakip.exe` ile bütün formları açıp yerleşimi, koyu temayı ve PDF/Excel dışa aktarmayı kontrol et; formları Visual Studio tasarımcısında aç.

## Kararlar

- **2026-12-29 — SQLite.** Program ek kurulum istemiyor ve veri katmanı Mac'te test edilebiliyor. Alternatif: Access; form tavsiye ediyor ama zorunlu tutmuyor, ayrıca ACE sürücüsü kurulumu gerekiyor.
- **2026-12-29 — .NET 8 WinForms.** Visual Studio 2022 ile açılıyor. .NET 8 desteği 2026-11-10'da bitti; .NET 10 için Visual Studio 2026 gerekiyor.
- **2026-12-29 — Hazır şifre yok.** İlk admin hesabı ilk açılışta oluşturuluyor; dosyalara şifre yazılmıyor.
- **2026-12-29 — Yetki kuralları çekirdek katmanda.** Yalnızca butonlar gizlenmiyor, veri işlemleri de yetkiyi denetliyor.

## Yapılanlar

- **2026-12-29 — Formların Visual Studio'da kod olarak açılması için düzeltme.** `RecyclingTracker.App.csproj` içinde formlara `SubType=Form` ve `DependentUpon` eklendi. Windows'ta doğrulanması bekleniyor.
- **2026-12-29 — Proje GitHub'a gönderildi.** Repodaki `HukukOfisi-Windows.zip` kaldırıldı (`e8b79f5` commit'inde duruyor), yerine `GeriDonusumToplamaVeTakipSistemi/` kondu. `CalisanProgram` repoda yok.
- **2026-12-29 — Formlar Visual Studio tasarım ekranı için sağlamlaştırıldı.** `Forms/*.Designer.cs` içindeki metin ve tema adları tam adla yazıldı; `OKUBENI.txt`'ye tasarım ekranını açma adımları eklendi. Tasarım ekranı Windows'ta henüz denenmedi.
- **2026-12-29 — Geri Dönüşüm Toplama ve Takip Sistemi yazıldı.** `GeriDonusumToplamaVeTakipSistemi/`: 11 form, 5 tablo, PDF ve Excel raporu, 15 test.
- **2026-12-29 — PrintTakip kaldırıldı.** `PrintTakip/`, `ProjeVeritabani.accdb` ve `önemli.txt` kullanıcı isteğiyle Çöp Sepeti'ne taşındı. Takip edilen dosyalar `e2d0dd1` commit'inde duruyor.
