using RecyclingTracker.Core.Domain;

namespace RecyclingTracker.Core.Data;

public sealed class MaterialTypeRepository(Database database)
{
    public List<MaterialType> Search(string search = "") => database.Query(
        """
        SELECT Id, Name, Description FROM MaterialTypes
        WHERE matches(Name, $search) OR matches(Description, $search)
        ORDER BY Name COLLATE TURKISH
        """,
        reader => new MaterialType(reader.GetInt64(0), reader.GetString(1), reader.GetString(2)),
        ("$search", search.Trim()));

    public void Add(User actor, MaterialType material)
    {
        Guard.Allowed(Permissions.CanManageOperations(actor));
        database.Execute(
            "INSERT INTO MaterialTypes (Name, Description) VALUES ($name, $description)", Parameters(material));
    }

    public void Update(User actor, MaterialType material)
    {
        Guard.Allowed(Permissions.CanManageOperations(actor));
        database.Execute(
            "UPDATE MaterialTypes SET Name = $name, Description = $description WHERE Id = $id", Parameters(material));
    }

    public void Delete(User actor, long id)
    {
        Guard.Allowed(Permissions.CanManageOperations(actor));
        database.Execute("DELETE FROM MaterialTypes WHERE Id = $id", ("$id", id));
    }

    private static (string, object?)[] Parameters(MaterialType material) =>
    [
        ("$id", material.Id), ("$name", Guard.Required(material.Name)),
        ("$description", material.Description.Trim()),
    ];
}
