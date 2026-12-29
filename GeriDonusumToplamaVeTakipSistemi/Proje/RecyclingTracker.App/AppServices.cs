using RecyclingTracker.Core.Data;

namespace RecyclingTracker.App;

public sealed class AppServices
{
    public AppServices(Database database)
    {
        Users = new UserRepository(database);
        Businesses = new BusinessRepository(database);
        Materials = new MaterialTypeRepository(database);
        Tasks = new CollectionTaskRepository(database);
        Records = new CollectionRecordRepository(database, Tasks);
    }

    public UserRepository Users { get; }
    public BusinessRepository Businesses { get; }
    public MaterialTypeRepository Materials { get; }
    public CollectionTaskRepository Tasks { get; }
    public CollectionRecordRepository Records { get; }
}
