using RecyclingTracker.Core.Domain;

namespace RecyclingTracker.Core.Data;

public sealed class BusinessRepository(Database database)
{
    public List<Business> Search(string search = "") => database.Query(
        """
        SELECT Id, Name, ContactName, Phone, Address FROM Businesses
        WHERE matches(Name, $search) OR matches(ContactName, $search)
           OR matches(Phone, $search) OR matches(Address, $search)
        ORDER BY Name COLLATE TURKISH
        """,
        reader => new Business(
            reader.GetInt64(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4)),
        ("$search", search.Trim()));

    public void Add(User actor, Business business)
    {
        Guard.Allowed(Permissions.CanManageOperations(actor));
        database.Execute(
            "INSERT INTO Businesses (Name, ContactName, Phone, Address) VALUES ($name, $contact, $phone, $address)",
            Parameters(business));
    }

    public void Update(User actor, Business business)
    {
        Guard.Allowed(Permissions.CanManageOperations(actor));
        database.Execute(
            """
            UPDATE Businesses SET Name = $name, ContactName = $contact, Phone = $phone, Address = $address
            WHERE Id = $id
            """,
            Parameters(business));
    }

    public void Delete(User actor, long id)
    {
        Guard.Allowed(Permissions.CanManageOperations(actor));
        database.Execute("DELETE FROM Businesses WHERE Id = $id", ("$id", id));
    }

    private static (string, object?)[] Parameters(Business business) =>
    [
        ("$id", business.Id), ("$name", Guard.Required(business.Name)), ("$contact", business.ContactName.Trim()),
        ("$phone", Guard.Required(business.Phone)), ("$address", Guard.Required(business.Address)),
    ];
}
