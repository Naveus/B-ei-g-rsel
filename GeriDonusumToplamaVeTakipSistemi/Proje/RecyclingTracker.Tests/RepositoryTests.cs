using RecyclingTracker.Core.Domain;

namespace RecyclingTracker.Tests;

public sealed class RepositoryTests : IDisposable
{
    private readonly TestContext context = new();

    public void Dispose() => context.Dispose();

    [Fact]
    public void Login_accepts_only_the_right_password()
    {
        Assert.Equal(UserRole.Admin, context.Users.Authenticate(" ADMIN ", TestContext.Password)?.Role);
        Assert.Null(context.Users.Authenticate("admin", "wrong"));
        Assert.Null(context.Users.Authenticate("nobody", TestContext.Password));
    }

    [Fact]
    public void First_admin_can_be_created_only_once() =>
        AssertError(DomainError.NotAllowed, () => context.Users.AddFirstAdmin("A", "b", TestContext.Password));

    [Fact]
    public void Manager_manages_only_staff()
    {
        Assert.All(context.Users.SearchManageable(context.Manager), user => Assert.Equal(UserRole.Staff, user.Role));
        AssertError(DomainError.NotAllowed,
            () => context.Users.Add(context.Manager, "X", "x", TestContext.Password, UserRole.Manager));
        AssertError(DomainError.NotAllowed, () => context.Users.Delete(context.Manager, context.Admin.Id));
        AssertError(DomainError.NotAllowed,
            () => context.Users.Update(context.Manager, context.Staff with { Role = UserRole.Admin }, ""));
    }

    [Fact]
    public void User_update_keeps_password_when_left_empty()
    {
        context.Users.Update(context.Admin, context.Staff with { FullName = "Yeni Ad" }, "");
        Assert.Equal("Yeni Ad", context.Users.Authenticate("staff", TestContext.Password)?.FullName);
    }

    [Fact]
    public void User_rules_are_enforced()
    {
        AssertError(DomainError.DuplicateName,
            () => context.Users.Add(context.Admin, "X", "STAFF", TestContext.Password, UserRole.Staff));
        AssertError(DomainError.PasswordTooShort,
            () => context.Users.Add(context.Admin, "X", "x", "12345", UserRole.Staff));
        AssertError(DomainError.CannotDeleteSelf, () => context.Users.Delete(context.Admin, context.Admin.Id));
        AssertError(DomainError.CannotChangeOwnRole,
            () => context.Users.Update(context.Admin, context.Admin with { Role = UserRole.Staff }, ""));
        context.AddTask();
        AssertError(DomainError.StaffHasTasks,
            () => context.Users.Update(context.Admin, context.Staff with { Role = UserRole.Manager }, ""));
        AssertError(DomainError.RecordInUse, () => context.Users.Delete(context.Admin, context.Staff.Id));
    }

    [Fact]
    public void Password_change_needs_the_current_password()
    {
        const string changed = "another-test-value";
        AssertError(DomainError.WrongPassword, () => context.Users.ChangePassword(context.Staff, "wrong", changed));
        context.Users.ChangePassword(context.Staff, TestContext.Password, changed);
        Assert.NotNull(context.Users.Authenticate("staff", changed));
    }

    [Fact]
    public void Appearance_is_stored_per_user()
    {
        context.Users.SetAppearance(context.Staff.Id, AppTheme.Dark, AccentColor.Purple);
        User staff = context.Users.Get(context.Staff.Id);
        Assert.Equal((AppTheme.Dark, AccentColor.Purple), (staff.Theme, staff.Accent));
        Assert.Equal(AppTheme.Light, context.Users.Get(context.Admin.Id).Theme);
    }

    [Fact]
    public void Business_can_be_searched_updated_and_deleted()
    {
        Business business = Assert.Single(context.Businesses.Search("ışık MARKET"));
        context.Businesses.Update(context.Manager, business with { Phone = "777" });
        Assert.Single(context.Businesses.Search("777"));
        AssertError(DomainError.NotAllowed, () => context.Businesses.Delete(context.Staff, business.Id));
        context.Businesses.Delete(context.Manager, business.Id);
        Assert.Empty(context.Businesses.Search());
    }

    [Fact]
    public void Material_can_be_added_updated_and_deleted()
    {
        Assert.Equal(5, context.Materials.Search().Count);
        context.Materials.Add(context.Manager, new MaterialType(0, "Ahşap", ""));
        MaterialType wood = Assert.Single(context.Materials.Search("AHŞAP"));
        context.Materials.Update(context.Manager, wood with { Description = "Palet" });
        Assert.Equal("Palet", Assert.Single(context.Materials.Search("palet")).Description);
        AssertError(DomainError.DuplicateName, () => context.Materials.Add(context.Manager, new MaterialType(0, "Cam", "")));
        context.Materials.Delete(context.Manager, wood.Id);
        Assert.Equal(5, context.Materials.Search().Count);
    }

    [Fact]
    public void Staff_sees_and_updates_only_own_tasks()
    {
        CollectionTask task = context.AddTask();
        Assert.Single(context.Tasks.Search(context.Staff));
        Assert.Empty(context.Tasks.Search(context.OtherStaff));
        context.Tasks.SetStatus(context.Staff, task.Id, CollectionTaskStatus.Completed);
        Assert.Single(context.Tasks.Search(context.Manager, status: CollectionTaskStatus.Completed));
        AssertError(DomainError.NotAllowed,
            () => context.Tasks.SetStatus(context.OtherStaff, task.Id, CollectionTaskStatus.Assigned));
        AssertError(DomainError.NotAllowed,
            () => context.Tasks.SetStatus(context.Staff, task.Id, CollectionTaskStatus.Cancelled));
        AssertError(DomainError.NotAllowed, () => context.Tasks.Add(context.Staff, context.TaskInput()));
    }

    [Fact]
    public void Record_lifecycle_updates_task_and_totals()
    {
        CollectionTask task = context.AddTask();
        context.Records.Add(context.Staff, context.RecordInput(task.Id));
        Assert.Equal(CollectionTaskStatus.InProgress, context.Tasks.Get(task.Id).Status);

        CollectionRecord record = Assert.Single(context.Records.Search(context.Staff, new RecordFilter()));
        context.Records.Update(context.Staff, record.Id, context.RecordInput(task.Id, quantity: 20.25m));
        Assert.Equal(new DashboardSummary(1, 0, 20.25m), context.Records.GetSummary(context.Staff, TestContext.Today));
        Assert.Equal(0, context.Records.GetSummary(context.OtherStaff, TestContext.Today).CollectedThisMonthKg);

        AssertError(DomainError.TaskHasRecords,
            () => context.Tasks.Update(context.Manager, task.Id, context.TaskInput(CollectionTaskStatus.Cancelled)));
        AssertError(DomainError.RecordInUse, () => context.Tasks.Delete(context.Manager, task.Id));
        AssertError(DomainError.NotAllowed, () => context.Records.Delete(context.OtherStaff, record.Id));

        context.Records.Delete(context.Staff, record.Id);
        context.Tasks.Delete(context.Manager, task.Id);
        Assert.Empty(context.Tasks.Search(context.Manager));
    }

    [Fact]
    public void Records_are_filtered_by_date_and_material()
    {
        CollectionTask task = context.AddTask();
        context.Records.Add(context.Staff, context.RecordInput(task.Id));
        context.Records.Add(context.Staff, context.RecordInput(task.Id, "Metal"));
        long glass = context.Materials.Search("Cam")[0].Id;

        Assert.Single(context.Records.Search(context.Admin, new RecordFilter(MaterialTypeId: glass)));
        Assert.Equal(2, context.Records.Search(
            context.Admin, new RecordFilter(From: TestContext.Today, To: TestContext.Today)).Count);
        Assert.Empty(context.Records.Search(context.Admin, new RecordFilter(From: TestContext.Today.AddDays(1))));
        AssertError(DomainError.InvalidDateRange, () => context.Records.Search(
            context.Admin, new RecordFilter(From: TestContext.Today, To: TestContext.Today.AddDays(-1))));
    }

    [Fact]
    public void Invalid_records_are_rejected()
    {
        CollectionTask task = context.AddTask();
        AssertError(DomainError.QuantityNotPositive,
            () => context.Records.Add(context.Staff, context.RecordInput(task.Id, quantity: 0)));
        AssertError(DomainError.RequiredFieldMissing,
            () => context.Records.Add(context.Staff, context.RecordInput(0)));
        context.Tasks.SetStatus(context.Manager, task.Id, CollectionTaskStatus.Cancelled);
        AssertError(DomainError.TaskCancelled,
            () => context.Records.Add(context.Staff, context.RecordInput(task.Id)));
    }

    private static void AssertError(DomainError expected, Action action) =>
        Assert.Equal(expected, Assert.Throws<DomainException>(action).Error);
}
