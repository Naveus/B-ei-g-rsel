namespace RecyclingTracker.Core.Domain;

public enum UserRole { Staff, Manager, Admin }

public enum CollectionTaskStatus { Assigned, InProgress, Completed, Cancelled }

public enum AppTheme { Light, Dark }

public enum AccentColor { Green, Blue, Purple }

public sealed record User(
    long Id, string FullName, string Username, UserRole Role, AppTheme Theme, AccentColor Accent)
{
    public bool IsStaff => Role == UserRole.Staff;
}

public sealed record Business(long Id, string Name, string ContactName, string Phone, string Address);

public sealed record MaterialType(long Id, string Name, string Description);

public sealed record CollectionTask(
    long Id, long BusinessId, string BusinessName, long AssignedUserId, string AssignedUserName,
    DateOnly PlannedOn, CollectionTaskStatus Status, string Notes);

public sealed record CollectionTaskInput(
    long BusinessId, long AssignedUserId, DateOnly PlannedOn, CollectionTaskStatus Status, string Notes);

public sealed record CollectionRecord(
    long Id, long TaskId, string BusinessName, long MaterialTypeId, string MaterialName, string CollectedBy,
    DateOnly CollectedOn, decimal QuantityKg, string Notes);

public sealed record CollectionRecordInput(
    long TaskId, long MaterialTypeId, DateOnly CollectedOn, decimal QuantityKg, string Notes);

public sealed record RecordFilter(
    string Search = "", long? MaterialTypeId = null, DateOnly? From = null, DateOnly? To = null);

public sealed record DashboardSummary(long OpenTasks, long CompletedTasks, decimal CollectedThisMonthKg);
