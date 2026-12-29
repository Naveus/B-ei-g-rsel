namespace RecyclingTracker.Core.Domain;

internal static class Guard
{
    public static string Required(string value) =>
        string.IsNullOrWhiteSpace(value) ? throw new DomainException(DomainError.RequiredFieldMissing) : value.Trim();

    public static long Selected(long id) =>
        id > 0 ? id : throw new DomainException(DomainError.RequiredFieldMissing);

    public static void Allowed(bool condition)
    {
        if (!condition) throw new DomainException(DomainError.NotAllowed);
    }
}
