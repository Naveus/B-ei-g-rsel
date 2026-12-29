using System.Security.Cryptography;

namespace RecyclingTracker.Core.Data;

internal static class PasswordHasher
{
    private const int Iterations = 600_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const char Separator = ':';

    public static string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        return Convert.ToHexString(salt) + Separator + Convert.ToHexString(Derive(password, salt));
    }

    public static bool Verify(string password, string storedHash)
    {
        string[] parts = storedHash.Split(Separator);
        byte[] expected = Convert.FromHexString(parts[1]);
        return CryptographicOperations.FixedTimeEquals(Derive(password, Convert.FromHexString(parts[0])), expected);
    }

    private static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
}
