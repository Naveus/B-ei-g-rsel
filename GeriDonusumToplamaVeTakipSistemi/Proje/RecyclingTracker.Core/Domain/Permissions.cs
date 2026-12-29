namespace RecyclingTracker.Core.Domain;

public static class Permissions
{
    public static bool CanManageOperations(User actor) => !actor.IsStaff;

    public static bool CanAccessTask(User actor, CollectionTask task) =>
        CanManageOperations(actor) || task.AssignedUserId == actor.Id;

    public static IReadOnlyList<UserRole> ManageableRoles(User actor) => actor.Role switch
    {
        UserRole.Admin => [UserRole.Staff, UserRole.Manager, UserRole.Admin],
        UserRole.Manager => [UserRole.Staff],
        _ => [],
    };
}
