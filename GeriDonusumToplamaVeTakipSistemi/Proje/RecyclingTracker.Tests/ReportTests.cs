using ClosedXML.Excel;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Reports;

namespace RecyclingTracker.Tests;

public sealed class ReportTests : IDisposable
{
    private readonly TestContext context = new();

    public void Dispose() => context.Dispose();

    [Fact]
    public void Excel_report_contains_records_and_totals()
    {
        string path = context.FilePath("report.xlsx");
        new ExcelReportWriter().Write(CreateReport(3), path);

        using XLWorkbook workbook = new(path);
        IXLWorksheet records = workbook.Worksheet(1);
        Assert.Equal("Işık Market", records.Cell(6, 2).GetString());
        Assert.Equal(37.5, records.Cell(9, 4).GetDouble());
        Assert.Equal(3, workbook.Worksheet(2).Cell(2, 2).GetDouble());
    }

    [Fact]
    public void Pdf_report_is_written()
    {
        GlobalFontSettings.FontResolver ??= new SystemArialResolver();
        string path = Environment.GetEnvironmentVariable("REPORT_SAMPLE_PATH") ?? context.FilePath("report.pdf");
        new PdfReportWriter().Write(CreateReport(45), path);

        using PdfDocument document = PdfReader.Open(path, PdfDocumentOpenMode.Import);
        Assert.Equal(2, document.PageCount);
        Assert.True(document.Pages[0].Width.Point > document.Pages[0].Height.Point);
    }

    private CollectionReport CreateReport(int recordCount)
    {
        CollectionTask task = context.AddTask();
        for (int i = 0; i < recordCount; i++) context.Records.Add(context.Staff, context.RecordInput(task.Id));
        return new CollectionReport(
            TestContext.Today, TestContext.Today, "Tüm malzemeler", context.Admin.FullName, DateTime.Now,
            context.Records.Search(context.Admin, new RecordFilter()));
    }

    private sealed class SystemArialResolver : IFontResolver
    {
        private static readonly string FontDirectory = OperatingSystem.IsMacOS()
            ? "/System/Library/Fonts/Supplemental"
            : Environment.GetFolderPath(Environment.SpecialFolder.Fonts);

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic) =>
            new(isBold ? "Arial Bold.ttf" : "Arial.ttf");

        public byte[] GetFont(string faceName) =>
            File.ReadAllBytes(Path.Combine(FontDirectory, OperatingSystem.IsMacOS() ? faceName : WindowsName(faceName)));

        private static string WindowsName(string faceName) => faceName == "Arial Bold.ttf" ? "arialbd.ttf" : "arial.ttf";
    }
}
