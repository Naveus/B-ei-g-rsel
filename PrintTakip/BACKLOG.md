# BACKLOG — PrintTakip

## Devam Edenler

_(yok)_

## Ertelenenler

- **2026-12-09 — FormAna.cs nullable uyarıları (CS8600/CS8603/CS8604, ~20 adet).** Neden: giriş performansı işinin kapsamı dışında kaldı. Nerede: `FormAna.cs` satır 141, 189, 225, 371, 391-395, 428, 584, 612-633. Nasıl: `Convert.ToString(...)` dönüşlerini `?? ""` ile ele al; `Tek()` dönüş tipini `object?` yap, çağıranlarda null kontrolü ekle.
- **2026-12-09 — CA1416 platform uyarıları.** Neden: `GenerateAssemblyInfo=false` olduğu için `SupportedOSPlatform("windows")` özniteliği üretilmiyor. Nerede: `PrintTakip.csproj`. Nasıl: `GenerateAssemblyInfo`'yu kaldır ya da `[assembly: SupportedOSPlatform("windows")]` ekle; önce `Properties/` altındaki AssemblyInfo ile çakışmayı kontrol et.

## Kararlar

- **2026-12-09 — Veritabanı yolu bulma stratejisi.** Sıra: (1) `%LocalAppData%\PrintTakip\veritabani-yolu.txt` önbelleği, (2) exe klasöründen yukarı doğru üst klasörler, (3) son çare olarak `C:\` taraması (`EnumerationOptions`, reparse point ve System klasörleri atlanır). Bulunan yol önbelleğe yazılır. Neden: eski kod her açılışta (ve Çıkış → `Application.Restart` sonrası) tüm C diskini tarıyordu. Alternatif: yolu App.config'e sabit yazmak; makineler arası taşınabilirliği bozduğu için seçilmedi.
- **2026-12-09 — OLE DB bağlantı havuzu açıldı.** Bağlantı cümlesinden `OLE DB Services=-2` kaldırıldı. Neden: havuz kapalıyken her sorgu Access dosyasını sıfırdan açıyordu.

- **2026-12-09 — Hedef çatı .NET 8'e düşürüldü.** `net10.0-windows` → `net8.0-windows`, `System.Data.OleDb` 10.0.0 → 8.0.1 (8.x serisinin en güncel sürümü). Neden: kullanıcı gereksinimi. Not: .NET 8 LTS desteği 2026-11-10'da sona erdi; güvenlik yamaları için ileride .NET 10 LTS'e dönüş değerlendirilmeli.

## Yapılanlar

- **2026-12-09 — Proje GitHub reposuna (Naveus/B-ei-g-rsel) taşındı.** Proje, `önemli.txt` ve `ProjeVeritabani.accdb` klon klasörüne alındı; okul projesi olduğu için veritabanı da repoya dahil edildi, `.gitignore`'da sadece `*.laccdb` kilit dosyası hariç tutuluyor.
- **2026-12-09 — .NET 8'e geçiş.** `PrintTakip.csproj` güncellendi; .NET 8.0.428 SDK ile derleme doğrulandı (yeni hata/uyarı yok). `önemli.txt` yeni veritabanı arama davranışına göre güncellendi.

- **2026-12-09 — Giriş/kayıt yavaşlığı ve donma giderildi.**
  - `Veritabani` sınıfı `Form1.cs` içinden yeni `Veritabani.cs` dosyasına taşındı; asenkron `GetConnectionStringAsync()` eklendi (hata alınırsa sonraki denemede yeniden arar).
  - `Form1.cs`: giriş sorgusu ve PBKDF2 doğrulaması `Task.Run` ile arka plana alındı; işlem sürerken butonlar kilitli ve bekleme imleci açık; form açılırken veritabanı yolu önceden çözülüyor.
  - `Form2.cs`: kayıt işlemi aynı şekilde arka plana alındı.
