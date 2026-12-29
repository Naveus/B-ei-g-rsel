using Microsoft.Data.Sqlite;
using RecyclingTracker.Core.Domain;

namespace RecyclingTracker.Core.Data;

public sealed class UserRepository(Database database)
{
    public const int MinimumPasswordLength = 6;

    private const string SelectUsers = "SELECT Id, FullName, Username, Role, Theme, Accent, PasswordHash FROM Users";

    public bool HasAnyUser() => database.Scalar("SELECT COUNT(*) FROM Users") > 0;

    public User Get(long id) => database.Query($"{SelectUsers} WHERE Id = $id", Map, ("$id", id)).Single();

    public List<User> SearchManageable(User actor, string search = "")
    {
        IReadOnlyList<UserRole> roles = Permissions.ManageableRoles(actor);
        return Search(search).Where(user => roles.Contains(user.Role)).ToList();
    }

    public List<User> GetStaff() => Search("").Where(user => user.IsStaff).ToList();

    public User? Authenticate(string username, string password)
    {
        (User User, string Hash)? match = database.Query<(User, string)?>(
            $"{SelectUsers} WHERE Username = $username",
            reader => (Map(reader), reader.GetString(6)),
            ("$username", username.Trim())).SingleOrDefault();
        return match is { } found && PasswordHasher.Verify(password, found.Hash) ? found.User : null;
    }

    public void AddFirstAdmin(string fullName, string username, string password)
    {
        Guard.Allowed(!HasAnyUser());
        Insert(fullName, username, password, UserRole.Admin);
    }

    public void Add(User actor, string fullName, string username, string password, UserRole role)
    {
        Guard.Allowed(Permissions.ManageableRoles(actor).Contains(role));
        Insert(fullName, username, password, role);
    }

    // An empty newPassword keeps the current one.
    public void Update(User actor, User changed, string newPassword)
    {
        string fullName = Guard.Required(changed.FullName);
        string username = Guard.Required(changed.Username);
        User current = Get(changed.Id);
        IReadOnlyList<UserRole> roles = Permissions.ManageableRoles(actor);
        Guard.Allowed(roles.Contains(current.Role) && roles.Contains(changed.Role));
        if (current.Role != changed.Role) EnsureRoleCanChange(actor, current);

        database.Execute(
            """
            UPDATE Users SET FullName = $fullName, Username = $username, Role = $role,
                PasswordHash = COALESCE($hash, PasswordHash)
            WHERE Id = $id
            """,
            ("$fullName", fullName), ("$username", username), ("$role", changed.Role.ToString()),
            ("$hash", newPassword.Length == 0 ? null : HashValidated(newPassword)), ("$id", changed.Id));
    }

    public void Delete(User actor, long id)
    {
        if (id == actor.Id) throw new DomainException(DomainError.CannotDeleteSelf);
        Guard.Allowed(Permissions.ManageableRoles(actor).Contains(Get(id).Role));
        database.Execute("DELETE FROM Users WHERE Id = $id", ("$id", id));
    }

    public void SetAppearance(long id, AppTheme theme, AccentColor accent) => database.Execute(
        "UPDATE Users SET Theme = $theme, Accent = $accent WHERE Id = $id",
        ("$theme", theme.ToString()), ("$accent", accent.ToString()), ("$id", id));

    public void ChangePassword(User user, string currentPassword, string newPassword)
    {
        if (Authenticate(Get(user.Id).Username, currentPassword) is null)
        {
            throw new DomainException(DomainError.WrongPassword);
        }
        database.Execute(
            "UPDATE Users SET PasswordHash = $hash WHERE Id = $id",
            ("$hash", HashValidated(newPassword)), ("$id", user.Id));
    }

    private List<User> Search(string search) => database.Query(
        $"""
        {SelectUsers}
        WHERE matches(FullName, $search) OR matches(Username, $search)
        ORDER BY FullName COLLATE TURKISH
        """,
        Map, ("$search", search.Trim()));

    private void Insert(string fullName, string username, string password, UserRole role) => database.Execute(
        """
        INSERT INTO Users (FullName, Username, PasswordHash, Role, Theme, Accent)
        VALUES ($fullName, $username, $hash, $role, $theme, $accent)
        """,
        ("$fullName", Guard.Required(fullName)), ("$username", Guard.Required(username)),
        ("$hash", HashValidated(password)), ("$role", role.ToString()),
        ("$theme", nameof(AppTheme.Light)), ("$accent", nameof(AccentColor.Green)));

    private void EnsureRoleCanChange(User actor, User current)
    {
        if (current.Id == actor.Id) throw new DomainException(DomainError.CannotChangeOwnRole);
        long tasks = database.Scalar(
            "SELECT COUNT(*) FROM CollectionTasks WHERE AssignedUserId = $id", ("$id", current.Id));
        if (tasks > 0) throw new DomainException(DomainError.StaffHasTasks);
    }

    private static string HashValidated(string password) => password.Length < MinimumPasswordLength
        ? throw new DomainException(DomainError.PasswordTooShort)
        : PasswordHasher.Hash(password);

    private static User Map(SqliteDataReader reader) => new(
        reader.GetInt64(0), reader.GetString(1), reader.GetString(2), Enum.Parse<UserRole>(reader.GetString(3)),
        Enum.Parse<AppTheme>(reader.GetString(4)), Enum.Parse<AccentColor>(reader.GetString(5)));
}
