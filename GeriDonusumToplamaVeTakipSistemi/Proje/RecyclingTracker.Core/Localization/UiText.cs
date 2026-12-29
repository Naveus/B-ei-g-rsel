using System.Globalization;
using RecyclingTracker.Core.Data;
using RecyclingTracker.Core.Domain;

namespace RecyclingTracker.Core.Localization;

public static class UiText
{
    public const string AppName = "Geri Dönüşüm Toplama ve Takip Sistemi";
    public const string StudentName = "Furkan Taşoğlu";
    public const string CourseName = "Görsel Programlama Dersi Projesi";
    public const string WelcomeHint = "Devam etmek için butona ya da ekranda boş bir yere tıklayın";
    public const string Start = "Başla";

    public const string Login = "Giriş Yap";
    public const string LoginFailed = "Kullanıcı adı veya şifre hatalı.";
    public const string FirstAdmin = "İlk Admin Hesabı";
    public const string FirstAdminHint = "Sistemde henüz kullanıcı yok. Önce admin hesabını oluşturun.";
    public const string CreateAccount = "Hesabı Oluştur";
    public const string PasswordsDiffer = "Girdiğiniz iki şifre aynı değil.";

    public const string MainMenu = "Ana Menü";
    public const string Users = "Kullanıcı Yönetimi";
    public const string Businesses = "İşletme Yönetimi";
    public const string Materials = "Malzeme Yönetimi";
    public const string Planning = "Toplama Planlama";
    public const string MyTasks = "Görevlerim";
    public const string Records = "Toplama Kayıtları";
    public const string Reports = "Raporlama";
    public const string Settings = "Ayarlar";
    public const string SignOut = "Oturumu Kapat";
    public const string OpenTasks = "Açık görev";
    public const string CompletedTasks = "Tamamlanan görev";
    public const string CollectedThisMonth = "Bu ay toplanan (kg)";

    public const string FullName = "Ad Soyad *";
    public const string Username = "Kullanıcı Adı *";
    public const string Password = "Şifre";
    public const string PasswordRepeat = "Şifre (Tekrar)";
    public const string PasswordKeepHint = "Düzenlerken boş bırakırsanız şifre değişmez.";
    public const string Role = "Yetki";
    public const string BusinessName = "İşletme Adı *";
    public const string ContactName = "Yetkili Kişi";
    public const string Phone = "Telefon *";
    public const string Address = "Adres *";
    public const string MaterialName = "Malzeme Adı *";
    public const string Description = "Açıklama";

    public const string FullNameColumn = "Ad Soyad";
    public const string UsernameColumn = "Kullanıcı Adı";
    public const string PhoneColumn = "Telefon";
    public const string AddressColumn = "Adres";
    public const string Business = "İşletme";
    public const string Material = "Malzeme";
    public const string StaffMember = "Personel";
    public const string PlannedOn = "Planlanan Tarih";
    public const string Status = "Durum";
    public const string Notes = "Notlar";
    public const string CollectionTask = "Toplama Görevi";
    public const string CollectedOn = "Tarih";
    public const string QuantityKg = "Miktar (kg)";
    public const string RecordCount = "Kayıt Sayısı";
    public const string MaterialTotals = "Malzeme Toplamları";
    public const string Total = "Toplam";

    public const string Search = "Ara";
    public const string FromDate = "Başlangıç";
    public const string ToDate = "Bitiş";
    public const string AllStatuses = "Tüm durumlar";
    public const string AllMaterials = "Tüm malzemeler";
    public const string New = "Yeni Kayıt";
    public const string Save = "Kaydet";
    public const string Delete = "Sil";
    public const string ExportPdf = "PDF Oluştur";
    public const string ExportExcel = "Excel Oluştur";
    public const string NewEntry = "Yeni kayıt ekleniyor";
    public const string NoTaskSelected = "Listeden bir görev seçin";

    public const string Appearance = "Görünüm";
    public const string Theme = "Tema";
    public const string Accent = "Arayüz Rengi";
    public const string SaveAppearance = "Görünümü Kaydet";
    public const string AppearanceSaved = "Görünüm ayarları kaydedildi.";
    public const string ChangePassword = "Şifre Değiştir";
    public const string CurrentPassword = "Mevcut Şifre";
    public const string NewPassword = "Yeni Şifre";
    public const string NewPasswordRepeat = "Yeni Şifre (Tekrar)";
    public const string PasswordChanged = "Şifreniz değiştirildi.";

    public const string ConfirmDelete = "Seçili kayıt silinsin mi? Bu işlem geri alınamaz.";
    public const string ReportEmpty = "Seçilen tarih ve malzeme için kayıt bulunamadı.";
    public const string ReportOpenQuestion = "Rapor oluşturuldu. Şimdi açılsın mı?";
    public const string ReportFailed = "Rapor kaydedilemedi. Dosya başka bir programda açıksa kapatıp yeniden deneyin.";
    public const string ReportOpenFailed = "Rapor kaydedildi ancak bu dosya türünü açacak bir program bulunamadı.";
    public const string DatabaseFailed =
        "Veritabanı açılamadı. Programı yazma izni olan bir klasöre (ör. Masaüstü) taşıyıp yeniden deneyin.";
    public const string UnexpectedError = "Beklenmeyen bir hata oluştu.";

    public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("tr-TR");

    public static readonly IReadOnlyList<(string Name, string Description)> DefaultMaterials =
    [
        ("Plastik", "PET şişe, ambalaj ve sert plastikler"),
        ("Kağıt / Karton", "Karton koli, gazete ve ofis kağıdı"),
        ("Cam", "Şişe ve kavanoz"),
        ("Metal", "Alüminyum ve çelik kutu, hurda metal"),
        ("Elektronik Atık", "Kullanılmayan elektrikli ve elektronik eşya"),
    ];

    public static string Date(DateOnly date) => date.ToString("dd.MM.yyyy", Culture);

    public static string Quantity(decimal kilograms) => kilograms.ToString("N2", Culture);

    public static string TotalQuantity(decimal kilograms) => $"{Total}: {Quantity(kilograms)} kg";

    public static string SignedInAs(User user) => $"{user.FullName}  •  {Of(user.Role)}";

    public static string Editing(string name) => $"Düzenleniyor: {name}";

    public static string TaskTitle(CollectionTask task) => $"#{task.Id}  {task.BusinessName}  ({Date(task.PlannedOn)})";

    public static string ReportScope(DateOnly from, DateOnly to, string material) =>
        $"Tarih aralığı: {Date(from)} - {Date(to)}   |   Malzeme: {material}";

    public static string ReportCreated(DateTime createdAt, string createdBy) =>
        $"Oluşturulma: {createdAt.ToString("dd.MM.yyyy HH:mm", Culture)}   |   Hazırlayan: {createdBy}";

    public static string ReportFileName(DateTime createdAt) => $"Toplama_Raporu_{createdAt:yyyyMMdd_HHmm}";

    public static string FileFilter(string extension) => $"{extension.ToUpperInvariant()} (*.{extension})|*.{extension}";

    public static string Of(UserRole role) => role switch
    {
        UserRole.Admin => "Admin",
        UserRole.Manager => "Yönetici",
        UserRole.Staff => "Personel",
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };

    public static string Of(CollectionTaskStatus status) => status switch
    {
        CollectionTaskStatus.Assigned => "Atandı",
        CollectionTaskStatus.InProgress => "Devam ediyor",
        CollectionTaskStatus.Completed => "Tamamlandı",
        CollectionTaskStatus.Cancelled => "İptal edildi",
        _ => throw new ArgumentOutOfRangeException(nameof(status)),
    };

    public static string Of(AppTheme theme) => theme switch
    {
        AppTheme.Light => "Açık",
        AppTheme.Dark => "Koyu",
        _ => throw new ArgumentOutOfRangeException(nameof(theme)),
    };

    public static string Of(AccentColor accent) => accent switch
    {
        AccentColor.Green => "Yeşil",
        AccentColor.Blue => "Mavi",
        AccentColor.Purple => "Mor",
        _ => throw new ArgumentOutOfRangeException(nameof(accent)),
    };

    public static string Of(DomainError error) => error switch
    {
        DomainError.RequiredFieldMissing => "Zorunlu alanları doldurun.",
        DomainError.PasswordTooShort => $"Şifre en az {UserRepository.MinimumPasswordLength} karakter olmalıdır.",
        DomainError.WrongPassword => "Mevcut şifrenizi yanlış girdiniz.",
        DomainError.DuplicateName => "Bu ad zaten kullanılıyor.",
        DomainError.RecordInUse => "Bu kayıt başka kayıtlarda kullanıldığı için silinemez.",
        DomainError.NotAllowed => "Bu işlem için yetkiniz yok.",
        DomainError.CannotDeleteSelf => "Kendi hesabınızı silemezsiniz.",
        DomainError.CannotChangeOwnRole => "Kendi yetkinizi değiştiremezsiniz.",
        DomainError.StaffHasTasks => "Bu personele atanmış görevler var. Önce görevleri başka birine atayın.",
        DomainError.TaskCancelled => "İptal edilmiş bir görevin toplama kayıtları değiştirilemez.",
        DomainError.TaskHasRecords => "Toplama kaydı olan görev iptal edilemez.",
        DomainError.QuantityNotPositive => "Miktar sıfırdan büyük olmalıdır.",
        DomainError.InvalidDateRange => "Başlangıç tarihi bitiş tarihinden sonra olamaz.",
        _ => throw new ArgumentOutOfRangeException(nameof(error)),
    };
}
