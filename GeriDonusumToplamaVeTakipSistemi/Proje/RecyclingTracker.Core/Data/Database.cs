using System.Globalization;
using Microsoft.Data.Sqlite;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.Core.Data;

public sealed class Database(string filePath)
{
    private const int UniqueViolation = 2067;
    private const int ForeignKeyViolation = 787;
    private const int RestrictViolation = 1811;

    private const string Schema = """
        CREATE TABLE IF NOT EXISTS Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            FullName TEXT NOT NULL,
            Username TEXT NOT NULL COLLATE NOCASE UNIQUE,
            PasswordHash TEXT NOT NULL,
            Role TEXT NOT NULL,
            Theme TEXT NOT NULL,
            Accent TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Businesses (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL COLLATE NOCASE UNIQUE,
            ContactName TEXT NOT NULL,
            Phone TEXT NOT NULL,
            Address TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS MaterialTypes (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL COLLATE NOCASE UNIQUE,
            Description TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS CollectionTasks (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            BusinessId INTEGER NOT NULL REFERENCES Businesses(Id) ON DELETE RESTRICT,
            AssignedUserId INTEGER NOT NULL REFERENCES Users(Id) ON DELETE RESTRICT,
            PlannedOn TEXT NOT NULL,
            Status TEXT NOT NULL,
            Notes TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS CollectionRecords (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            TaskId INTEGER NOT NULL REFERENCES CollectionTasks(Id) ON DELETE RESTRICT,
            MaterialTypeId INTEGER NOT NULL REFERENCES MaterialTypes(Id) ON DELETE RESTRICT,
            CollectedOn TEXT NOT NULL,
            QuantityGrams INTEGER NOT NULL CHECK (QuantityGrams > 0),
            Notes TEXT NOT NULL
        );
        CREATE INDEX IF NOT EXISTS IX_CollectionTasks_AssignedUserId ON CollectionTasks(AssignedUserId);
        CREATE INDEX IF NOT EXISTS IX_CollectionTasks_BusinessId ON CollectionTasks(BusinessId);
        CREATE INDEX IF NOT EXISTS IX_CollectionRecords_TaskId ON CollectionRecords(TaskId);
        CREATE INDEX IF NOT EXISTS IX_CollectionRecords_CollectedOn ON CollectionRecords(CollectedOn);
        """;

    private static readonly CompareInfo TurkishCompare = UiText.Culture.CompareInfo;

    private readonly string connectionString = new SqliteConnectionStringBuilder
    {
        DataSource = filePath,
        ForeignKeys = true,
    }.ToString();

    public void Initialize()
    {
        bool isNew = Scalar("SELECT COUNT(*) FROM sqlite_master WHERE name = 'MaterialTypes'") == 0;
        Execute(Schema);
        if (!isNew) return;
        foreach ((string name, string description) in UiText.DefaultMaterials)
        {
            Execute("INSERT INTO MaterialTypes (Name, Description) VALUES ($name, $description)",
                ("$name", name), ("$description", description));
        }
    }

    internal void Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using SqliteConnection connection = Open();
        using SqliteTransaction transaction = connection.BeginTransaction();
        using SqliteCommand command = CreateCommand(connection, sql, parameters);
        command.Transaction = transaction;
        try
        {
            command.ExecuteNonQuery();
        }
        catch (SqliteException exception) when (ToDomainError(exception) is DomainError error)
        {
            throw new DomainException(error, exception);
        }
        transaction.Commit();
    }

    internal long Scalar(string sql, params (string Name, object? Value)[] parameters)
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = CreateCommand(connection, sql, parameters);
        return Convert.ToInt64(command.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    internal List<T> Query<T>(
        string sql, Func<SqliteDataReader, T> map, params (string Name, object? Value)[] parameters)
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = CreateCommand(connection, sql, parameters);
        using SqliteDataReader reader = command.ExecuteReader();
        List<T> rows = [];
        while (reader.Read()) rows.Add(map(reader));
        return rows;
    }

    private static DomainError? ToDomainError(SqliteException exception) => exception.SqliteExtendedErrorCode switch
    {
        UniqueViolation => DomainError.DuplicateName,
        ForeignKeyViolation or RestrictViolation => DomainError.RecordInUse,
        _ => null,
    };

    private SqliteConnection Open()
    {
        SqliteConnection connection = new(connectionString);
        connection.Open();
        // SQLite itself only folds ASCII case and sorts Turkish letters after Z.
        connection.CreateFunction("matches", (string text, string search) =>
            TurkishCompare.IndexOf(text, search, CompareOptions.IgnoreCase) >= 0);
        connection.CreateCollation("TURKISH", (left, right) =>
            TurkishCompare.Compare(left, right, CompareOptions.IgnoreCase));
        return connection;
    }

    private static SqliteCommand CreateCommand(
        SqliteConnection connection, string sql, (string Name, object? Value)[] parameters)
    {
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        foreach ((string name, object? value) in parameters)
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }
        return command;
    }
}
