using System.Diagnostics;
using System.Security.Cryptography;

namespace PrintTakip
{
    public static class Veritabani
    {
        private const string DatabaseFileName = "ProjeVeritabani.accdb";
        private const string ScanRoot = @"C:\";

        private static readonly string PathCacheFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PrintTakip", "veritabani-yolu.txt");

        private static readonly object SyncRoot = new object();
        private static Task<string>? connectionStringTask;

        public static Task<string> GetConnectionStringAsync()
        {
            lock (SyncRoot)
            {
                if (connectionStringTask == null || connectionStringTask.IsFaulted)
                {
                    connectionStringTask = Task.Run(BuildConnectionString);
                }
                return connectionStringTask;
            }
        }

        // Only safe after GetConnectionStringAsync has completed (login guarantees this for FormAna).
        public static string BaglantiCumlesi => GetConnectionStringAsync().GetAwaiter().GetResult();

        private static string BuildConnectionString()
        {
            return "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + LocateDatabase() + ";Mode=Share Deny None";
        }

        private static string LocateDatabase()
        {
            string? cachedPath = ReadCachedPath();
            if (cachedPath != null) return cachedPath;

            string path = FindNearExecutable() ?? ScanDrive();
            SaveCachedPath(path);
            return path;
        }

        private static string? ReadCachedPath()
        {
            if (!File.Exists(PathCacheFile)) return null;

            string path = File.ReadAllText(PathCacheFile).Trim();
            return File.Exists(path) ? path : null;
        }

        private static void SaveCachedPath(string path)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(PathCacheFile)!);
                File.WriteAllText(PathCacheFile, path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Trace.TraceWarning("Veritabanı yolu önbelleğe yazılamadı: " + ex.Message);
            }
        }

        private static string? FindNearExecutable()
        {
            for (DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
                 directory != null;
                 directory = directory.Parent)
            {
                string candidate = Path.Combine(directory.FullName, DatabaseFileName);
                if (File.Exists(candidate)) return candidate;
            }
            return null;
        }

        private static string ScanDrive()
        {
            EnumerationOptions options = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true,
                AttributesToSkip = FileAttributes.ReparsePoint | FileAttributes.System,
            };

            return Directory.EnumerateFiles(ScanRoot, DatabaseFileName, options).FirstOrDefault()
                ?? throw new FileNotFoundException("C diski içinde " + DatabaseFileName + " dosyası bulunamadı.");
        }

        public static string SifreHashle(string sifre)
        {
            byte[] tuz = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                sifre, tuz, 100000, HashAlgorithmName.SHA256, 32);
            return "v1$" + Convert.ToBase64String(tuz) + "$" + Convert.ToBase64String(hash);
        }

        public static bool SifreDogrula(string sifre, string kayitliDeger)
        {
            if (DuzMetinParolaMi(kayitliDeger))
            {
                return string.Equals(sifre, kayitliDeger, StringComparison.Ordinal);
            }

            string[] parcalar = kayitliDeger.Split('$');
            if (parcalar.Length != 3 || parcalar[0] != "v1") return false;

            try
            {
                byte[] tuz = Convert.FromBase64String(parcalar[1]);
                byte[] beklenen = Convert.FromBase64String(parcalar[2]);
                byte[] mevcut = Rfc2898DeriveBytes.Pbkdf2(
                    sifre, tuz, 100000, HashAlgorithmName.SHA256, beklenen.Length);
                return CryptographicOperations.FixedTimeEquals(mevcut, beklenen);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static bool DuzMetinParolaMi(string kayitliDeger)
        {
            return !string.IsNullOrEmpty(kayitliDeger) && !kayitliDeger.StartsWith("v1$", StringComparison.Ordinal);
        }
    }
}
