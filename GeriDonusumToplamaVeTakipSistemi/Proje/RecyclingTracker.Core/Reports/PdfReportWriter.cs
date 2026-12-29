using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.Core.Reports;

public sealed class PdfReportWriter : ICollectionReportWriter
{
    public const string FontName = "Arial";

    public string FileExtension => "pdf";

    public void Write(CollectionReport report, string filePath)
    {
        PdfDocumentRenderer renderer = new() { Document = CreateDocument(report) };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(filePath);
    }

    private static Document CreateDocument(CollectionReport report)
    {
        Document document = new();
        document.Info.Title = UiText.AppName;
        Style normal = document.Styles[StyleNames.Normal]!;
        normal.Font.Name = FontName;
        normal.Font.Size = 9;

        Section section = document.AddSection();
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.Orientation = Orientation.Landscape;
        section.PageSetup.LeftMargin = section.PageSetup.RightMargin = Unit.FromCentimeter(1.5);
        section.PageSetup.TopMargin = section.PageSetup.BottomMargin = Unit.FromCentimeter(1.8);

        Paragraph title = section.AddParagraph(UiText.AppName);
        title.Format.Font.Size = 16;
        title.Format.Font.Bold = true;
        title.Format.Font.Color = Color.Parse(ReportStyle.AccentHex);
        section.AddParagraph(UiText.ReportScope(report.From, report.To, report.MaterialFilter));
        section.AddParagraph(UiText.ReportCreated(report.CreatedAt, report.CreatedBy)).Format.SpaceAfter = 12;

        AddRecords(section, report);
        AddHeading(section, UiText.MaterialTotals);
        AddTotals(section, report);

        Paragraph footer = section.Footers.Primary.AddParagraph();
        footer.Format.Alignment = ParagraphAlignment.Right;
        footer.AddPageField();
        footer.AddText(" / ");
        footer.AddNumPagesField();
        return document;
    }

    private static void AddRecords(Section section, CollectionReport report)
    {
        Table table = AddTable(section, [2.4, 6.2, 3.6, 2.8, 4.6, 7.1],
            [UiText.CollectedOn, UiText.Business, UiText.Material, UiText.QuantityKg, UiText.StaffMember, UiText.Notes]);
        foreach (CollectionRecord record in report.Records)
        {
            AddRow(table, UiText.Date(record.CollectedOn), record.BusinessName, record.MaterialName,
                UiText.Quantity(record.QuantityKg), record.CollectedBy, record.Notes);
        }
        AddRow(table, "", "", UiText.Total, UiText.Quantity(report.TotalKg), "", "").Format.Font.Bold = true;
    }

    private static void AddTotals(Section section, CollectionReport report)
    {
        Table table = AddTable(section, [6, 3, 3.4], [UiText.Material, UiText.RecordCount, UiText.QuantityKg]);
        foreach (MaterialTotal total in report.TotalsByMaterial)
        {
            AddRow(table, total.MaterialName, total.RecordCount.ToString(UiText.Culture),
                UiText.Quantity(total.QuantityKg));
        }
    }

    private static void AddHeading(Section section, string text)
    {
        Paragraph heading = section.AddParagraph(text);
        heading.Format.Font.Size = 12;
        heading.Format.Font.Bold = true;
        heading.Format.SpaceBefore = 16;
        heading.Format.SpaceAfter = 6;
        heading.Format.KeepWithNext = true;
    }

    private static Table AddTable(Section section, double[] widthsInCentimeters, string[] titles)
    {
        Table table = section.AddTable();
        table.Borders.Width = 0.5;
        table.Borders.Color = Colors.LightGray;
        table.TopPadding = table.BottomPadding = 3;
        foreach (double width in widthsInCentimeters) table.AddColumn(Unit.FromCentimeter(width));

        Row header = AddRow(table, titles);
        header.HeadingFormat = true;
        header.Shading.Color = Color.Parse(ReportStyle.AccentHex);
        header.Format.Font.Color = Colors.White;
        header.Format.Font.Bold = true;
        return table;
    }

    private static Row AddRow(Table table, params string[] values)
    {
        Row row = table.AddRow();
        for (int i = 0; i < values.Length; i++) row.Cells[i].AddParagraph(values[i]);
        return row;
    }
}
