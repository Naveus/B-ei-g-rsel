using RecyclingTracker.Core.Domain;

namespace RecyclingTracker.Core.Reports;

public sealed record MaterialTotal(string MaterialName, int RecordCount, decimal QuantityKg);

public sealed record CollectionReport(
    DateOnly From, DateOnly To, string MaterialFilter, string CreatedBy, DateTime CreatedAt,
    IReadOnlyList<CollectionRecord> Records)
{
    public decimal TotalKg => Records.Sum(record => record.QuantityKg);

    public IReadOnlyList<MaterialTotal> TotalsByMaterial => Records
        .GroupBy(record => record.MaterialName)
        .Select(group => new MaterialTotal(group.Key, group.Count(), group.Sum(record => record.QuantityKg)))
        .OrderByDescending(total => total.QuantityKg)
        .ToList();
}

public interface ICollectionReportWriter
{
    string FileExtension { get; }

    void Write(CollectionReport report, string filePath);
}
