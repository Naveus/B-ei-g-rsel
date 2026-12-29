using Microsoft.Data.Sqlite;
using RecyclingTracker.Core.Domain;

namespace RecyclingTracker.Core.Data;

public sealed class CollectionTaskRepository(Database database)
{
    private const string SelectTasks = """
        SELECT t.Id, t.BusinessId, b.Name, t.AssignedUserId, u.FullName, t.PlannedOn, t.Status, t.Notes
        FROM CollectionTasks t
        JOIN Businesses b ON b.Id = t.BusinessId
        JOIN Users u ON u.Id = t.AssignedUserId
        """;

    // Staff only see the tasks assigned to them.
    public List<CollectionTask> Search(User actor, string search = "", CollectionTaskStatus? status = null) =>
        database.Query(
            $"""
            {SelectTasks}
            WHERE (matches(b.Name, $search) OR matches(u.FullName, $search) OR matches(t.Notes, $search))
              AND ($status IS NULL OR t.Status = $status)
              AND ($staffId IS NULL OR t.AssignedUserId = $staffId)
            ORDER BY t.PlannedOn DESC, t.Id DESC
            """,
            Map, ("$search", search.Trim()), ("$status", status?.ToString()),
            ("$staffId", actor.IsStaff ? actor.Id : null));

    public CollectionTask Get(long id) =>
        database.Query($"{SelectTasks} WHERE t.Id = $id", Map, ("$id", id)).Single();

    public void Add(User actor, CollectionTaskInput input)
    {
        Guard.Allowed(Permissions.CanManageOperations(actor));
        database.Execute(
            """
            INSERT INTO CollectionTasks (BusinessId, AssignedUserId, PlannedOn, Status, Notes)
            VALUES ($businessId, $userId, $plannedOn, $status, $notes)
            """,
            Parameters(input));
    }

    public void Update(User actor, long id, CollectionTaskInput input)
    {
        Guard.Allowed(Permissions.CanManageOperations(actor));
        EnsureCanBecome(id, input.Status);
        database.Execute(
            """
            UPDATE CollectionTasks SET BusinessId = $businessId, AssignedUserId = $userId, PlannedOn = $plannedOn,
                Status = $status, Notes = $notes
            WHERE Id = $id
            """,
            [.. Parameters(input), ("$id", id)]);
    }

    public void SetStatus(User actor, long id, CollectionTaskStatus status)
    {
        CollectionTask task = Get(id);
        Guard.Allowed(Permissions.CanAccessTask(actor, task));
        bool touchesCancellation =
            status == CollectionTaskStatus.Cancelled || task.Status == CollectionTaskStatus.Cancelled;
        Guard.Allowed(!actor.IsStaff || !touchesCancellation);
        EnsureCanBecome(id, status);
        database.Execute(
            "UPDATE CollectionTasks SET Status = $status WHERE Id = $id", ("$status", status.ToString()), ("$id", id));
    }

    public void Delete(User actor, long id)
    {
        Guard.Allowed(Permissions.CanManageOperations(actor));
        database.Execute("DELETE FROM CollectionTasks WHERE Id = $id", ("$id", id));
    }

    private void EnsureCanBecome(long id, CollectionTaskStatus status)
    {
        if (status != CollectionTaskStatus.Cancelled) return;
        long records = database.Scalar("SELECT COUNT(*) FROM CollectionRecords WHERE TaskId = $id", ("$id", id));
        if (records > 0) throw new DomainException(DomainError.TaskHasRecords);
    }

    private static (string, object?)[] Parameters(CollectionTaskInput input) =>
    [
        ("$businessId", Guard.Selected(input.BusinessId)), ("$userId", Guard.Selected(input.AssignedUserId)),
        ("$plannedOn", DbValue.FromDate(input.PlannedOn)), ("$status", input.Status.ToString()),
        ("$notes", input.Notes.Trim()),
    ];

    private static CollectionTask Map(SqliteDataReader reader) => new(
        reader.GetInt64(0), reader.GetInt64(1), reader.GetString(2), reader.GetInt64(3), reader.GetString(4),
        DbValue.ToDate(reader.GetString(5)), Enum.Parse<CollectionTaskStatus>(reader.GetString(6)),
        reader.GetString(7));
}
