using Microsoft.Data.Sqlite;
using RecyclingTracker.Core.Domain;

namespace RecyclingTracker.Core.Data;

public sealed class CollectionRecordRepository(Database database, CollectionTaskRepository tasks)
{
    // Staff only see the records of their own tasks.
    public List<CollectionRecord> Search(User actor, RecordFilter filter)
    {
        if (filter.From > filter.To) throw new DomainException(DomainError.InvalidDateRange);
        return database.Query(
            """
            SELECT r.Id, r.TaskId, b.Name, r.MaterialTypeId, m.Name, u.FullName, r.CollectedOn, r.QuantityGrams, r.Notes
            FROM CollectionRecords r
            JOIN CollectionTasks t ON t.Id = r.TaskId
            JOIN Businesses b ON b.Id = t.BusinessId
            JOIN Users u ON u.Id = t.AssignedUserId
            JOIN MaterialTypes m ON m.Id = r.MaterialTypeId
            WHERE (matches(b.Name, $search) OR matches(u.FullName, $search) OR matches(r.Notes, $search))
              AND ($materialId IS NULL OR r.MaterialTypeId = $materialId)
              AND ($from IS NULL OR r.CollectedOn >= $from)
              AND ($to IS NULL OR r.CollectedOn <= $to)
              AND ($staffId IS NULL OR t.AssignedUserId = $staffId)
            ORDER BY r.CollectedOn DESC, r.Id DESC
            """,
            Map, ("$search", filter.Search.Trim()), ("$materialId", filter.MaterialTypeId),
            ("$from", DbValue.FromDate(filter.From)), ("$to", DbValue.FromDate(filter.To)),
            ("$staffId", actor.IsStaff ? actor.Id : null));
    }

    // The first record also moves a waiting task to "in progress".
    public void Add(User actor, CollectionRecordInput input)
    {
        EnsureTaskAccepts(actor, Guard.Selected(input.TaskId));
        database.Execute(
            """
            INSERT INTO CollectionRecords (TaskId, MaterialTypeId, CollectedOn, QuantityGrams, Notes)
            VALUES ($taskId, $materialId, $collectedOn, $grams, $notes);
            UPDATE CollectionTasks SET Status = $inProgress WHERE Id = $taskId AND Status = $assigned;
            """,
            [
                .. Parameters(input), ("$inProgress", nameof(CollectionTaskStatus.InProgress)),
                ("$assigned", nameof(CollectionTaskStatus.Assigned)),
            ]);
    }

    public void Update(User actor, long id, CollectionRecordInput input)
    {
        EnsureTaskAccepts(actor, GetTaskId(id));
        EnsureTaskAccepts(actor, Guard.Selected(input.TaskId));
        database.Execute(
            """
            UPDATE CollectionRecords SET TaskId = $taskId, MaterialTypeId = $materialId, CollectedOn = $collectedOn,
                QuantityGrams = $grams, Notes = $notes
            WHERE Id = $id
            """,
            [.. Parameters(input), ("$id", id)]);
    }

    public void Delete(User actor, long id)
    {
        EnsureTaskAccepts(actor, GetTaskId(id));
        database.Execute("DELETE FROM CollectionRecords WHERE Id = $id", ("$id", id));
    }

    public DashboardSummary GetSummary(User actor, DateOnly today)
    {
        List<CollectionTask> visibleTasks = tasks.Search(actor);
        DateOnly monthStart = new(today.Year, today.Month, 1);
        DateOnly monthEnd = monthStart.AddMonths(1).AddDays(-1);
        return new DashboardSummary(
            visibleTasks.Count(task => task.Status is CollectionTaskStatus.Assigned or CollectionTaskStatus.InProgress),
            visibleTasks.Count(task => task.Status == CollectionTaskStatus.Completed),
            Search(actor, new RecordFilter(From: monthStart, To: monthEnd)).Sum(record => record.QuantityKg));
    }

    private long GetTaskId(long recordId) =>
        database.Query("SELECT TaskId FROM CollectionRecords WHERE Id = $id", reader => reader.GetInt64(0),
            ("$id", recordId)).Single();

    private void EnsureTaskAccepts(User actor, long taskId)
    {
        CollectionTask task = tasks.Get(taskId);
        Guard.Allowed(Permissions.CanAccessTask(actor, task));
        if (task.Status == CollectionTaskStatus.Cancelled) throw new DomainException(DomainError.TaskCancelled);
    }

    private static (string, object?)[] Parameters(CollectionRecordInput input)
    {
        long grams = DbValue.ToGrams(input.QuantityKg);
        if (grams <= 0) throw new DomainException(DomainError.QuantityNotPositive);
        return
        [
            ("$taskId", input.TaskId), ("$materialId", Guard.Selected(input.MaterialTypeId)),
            ("$collectedOn", DbValue.FromDate(input.CollectedOn)), ("$grams", grams), ("$notes", input.Notes.Trim()),
        ];
    }

    private static CollectionRecord Map(SqliteDataReader reader) => new(
        reader.GetInt64(0), reader.GetInt64(1), reader.GetString(2), reader.GetInt64(3), reader.GetString(4),
        reader.GetString(5), DbValue.ToDate(reader.GetString(6)), DbValue.ToKilograms(reader.GetInt64(7)),
        reader.GetString(8));
}
