using ClosedXML.Excel;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.Core.Reports;

public sealed class ExcelReportWriter : ICollectionReportWriter
{
    private const string QuantityFormat = "#,##0.00";
    private const string DateFormat = "dd.mm.yyyy";
    private const int HeaderRow = 5;

    public string FileExtension => "xlsx";

    public void Write(CollectionReport report, string filePath)
    {
        using XLWorkbook workbook = new();
        WriteRecords(workbook.AddWorksheet(UiText.Records), report);
        WriteTotals(workbook.AddWorksheet(UiText.MaterialTotals), report);
        workbook.SaveAs(filePath);
    }

    private static void WriteRecords(IXLWorksheet sheet, CollectionReport report)
    {
        sheet.Cell(1, 1).Value = UiText.AppName;
        sheet.Cell(1, 1).Style.Font.SetBold().Font.SetFontSize(14);
        sheet.Cell(2, 1).Value = UiText.ReportScope(report.From, report.To, report.MaterialFilter);
        sheet.Cell(3, 1).Value = UiText.ReportCreated(report.CreatedAt, report.CreatedBy);
        WriteHeader(sheet, HeaderRow,
            UiText.CollectedOn, UiText.Business, UiText.Material, UiText.QuantityKg, UiText.StaffMember, UiText.Notes);

        int row = HeaderRow;
        foreach (CollectionRecord record in report.Records)
        {
            row++;
            sheet.Cell(row, 1).Value = record.CollectedOn.ToDateTime(TimeOnly.MinValue);
            sheet.Cell(row, 1).Style.DateFormat.Format = DateFormat;
            sheet.Cell(row, 2).Value = record.BusinessName;
            sheet.Cell(row, 3).Value = record.MaterialName;
            WriteQuantity(sheet.Cell(row, 4), record.QuantityKg);
            sheet.Cell(row, 5).Value = record.CollectedBy;
            sheet.Cell(row, 6).Value = record.Notes;
        }
        sheet.Cell(row + 1, 3).Value = UiText.Total;
        WriteQuantity(sheet.Cell(row + 1, 4), report.TotalKg);
        sheet.Row(row + 1).Style.Font.SetBold();
        sheet.SheetView.FreezeRows(HeaderRow);
        SetWidths(sheet, 14, 32, 18, 14, 24, 40);
    }

    private static void WriteTotals(IXLWorksheet sheet, CollectionReport report)
    {
        WriteHeader(sheet, 1, UiText.Material, UiText.RecordCount, UiText.QuantityKg);
        int row = 1;
        foreach (MaterialTotal total in report.TotalsByMaterial)
        {
            row++;
            sheet.Cell(row, 1).Value = total.MaterialName;
            sheet.Cell(row, 2).Value = total.RecordCount;
            WriteQuantity(sheet.Cell(row, 3), total.QuantityKg);
        }
        SetWidths(sheet, 24, 14, 14);
    }

    private static void WriteHeader(IXLWorksheet sheet, int row, params string[] titles)
    {
        for (int i = 0; i < titles.Length; i++) sheet.Cell(row, i + 1).Value = titles[i];
        IXLStyle style = sheet.Range(row, 1, row, titles.Length).Style;
        style.Font.SetBold().Font.SetFontColor(XLColor.White);
        style.Fill.SetBackgroundColor(XLColor.FromHtml(ReportStyle.AccentHex));
    }

    private static void WriteQuantity(IXLCell cell, decimal quantity)
    {
        cell.Value = quantity;
        cell.Style.NumberFormat.Format = QuantityFormat;
    }

    private static void SetWidths(IXLWorksheet sheet, params double[] widths)
    {
        for (int i = 0; i < widths.Length; i++) sheet.Column(i + 1).Width = widths[i];
    }
}
