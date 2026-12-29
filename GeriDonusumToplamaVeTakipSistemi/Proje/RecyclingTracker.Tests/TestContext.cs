using Microsoft.Data.Sqlite;
using RecyclingTracker.Core.Data;
using RecyclingTracker.Core.Domain;

namespace RecyclingTracker.Tests;

public sealed class TestContext : IDisposable
{
    public const string Password = "test-only-value";
    public static readonly DateOnly Today = new(2026, 12, 29);

    private readonly string directory = Directory.CreateTempSubdirectory().FullName;

    public TestContext()
    {
        Database database = new(FilePath("test.db"));
        database.Initialize();
        Users = new UserRepository(database);
        Businesses = new BusinessRepository(database);
        Materials = new MaterialTypeRepository(database);
        Tasks = new CollectionTaskRepository(database);
        Records = new CollectionRecordRepository(database, Tasks);

        Users.AddFirstAdmin("Admin User", "admin", Password);
        Admin = Find("admin");
        Manager = AddUser("manager", UserRole.Manager);
        Staff = AddUser("staff", UserRole.Staff);
        OtherStaff = AddUser("other", UserRole.Staff);
        Businesses.Add(Manager, new Business(0, "Işık Market", "Ayşe", "555", "Söğüt"));
    }

    public UserRepository Users { get; }
    public BusinessRepository Businesses { get; }
    public MaterialTypeRepository Materials { get; }
    public CollectionTaskRepository Tasks { get; }
    public CollectionRecordRepository Records { get; }
    public User Admin { get; }
    public User Manager { get; }
    public User Staff { get; }
    public User OtherStaff { get; }

    public string FilePath(string name) => Path.Combine(directory, name);

    public CollectionTaskInput TaskInput(CollectionTaskStatus status = CollectionTaskStatus.Assigned) =>
        new(Businesses.Search()[0].Id, Staff.Id, Today, status, "");

    public CollectionTask AddTask()
    {
        Tasks.Add(Manager, TaskInput());
        return Tasks.Search(Manager)[0];
    }

    public CollectionRecordInput RecordInput(long taskId, string material = "Cam", decimal quantity = 12.5m) =>
        new(taskId, Materials.Search(material)[0].Id, Today, quantity, "Şişeler, ğüışöç");

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        Directory.Delete(directory, recursive: true);
    }

    private User AddUser(string username, UserRole role)
    {
        Users.Add(Admin, username, username, Password, role);
        return Find(username);
    }

    private User Find(string username) => Users.Authenticate(username, Password)!;
}
