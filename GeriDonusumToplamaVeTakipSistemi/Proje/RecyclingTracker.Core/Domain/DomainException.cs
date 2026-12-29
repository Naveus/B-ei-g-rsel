namespace RecyclingTracker.Core.Domain;

public enum DomainError
{
    RequiredFieldMissing,
    PasswordTooShort,
    WrongPassword,
    DuplicateName,
    RecordInUse,
    NotAllowed,
    CannotDeleteSelf,
    CannotChangeOwnRole,
    StaffHasTasks,
    TaskCancelled,
    TaskHasRecords,
    QuantityNotPositive,
    InvalidDateRange,
}

public sealed class DomainException(DomainError error, Exception? innerException = null)
    : Exception(error.ToString(), innerException)
{
    public DomainError Error { get; } = error;
}
