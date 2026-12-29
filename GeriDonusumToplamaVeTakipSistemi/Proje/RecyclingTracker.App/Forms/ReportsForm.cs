using System.ComponentModel;
using System.Diagnostics;
using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;
using RecyclingTracker.Core.Reports;

namespace RecyclingTracker.App.Forms;

public partial class ReportsForm : BaseForm
{
    private readonly AppServices services;
    private readonly User actor;
    private List<CollectionRecord> records = [];

    public ReportsForm(AppServices services, User actor)
    {
        this.services = services;
        this.actor = actor;
        InitializeComponent();
        recordsGrid.Configure(
            (nameof(CollectionRecord.CollectedOn), UiText.CollectedOn, 80),
            (nameof(CollectionRecord.BusinessName), UiText.Business, 150),
            (nameof(CollectionRecord.MaterialName), UiText.Material, 110),
            (nameof(CollectionRecord.QuantityKg), UiText.QuantityKg, 80),
            (nameof(CollectionRecord.CollectedBy), UiText.StaffMember, 120),
            (nameof(CollectionRecord.Notes), UiText.Notes, 150));
        materialFilterComboBox.Fill<MaterialType?>(
            [null, .. services.Materials.Search()], material => material?.Name ?? UiText.AllMaterials);
        fromPicker.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        toPicker.Value = DateTime.Today;
        materialFilterComboBox.SelectedIndexChanged += Filter_Changed;
        fromPicker.ValueChanged += Filter_Changed;
        toPicker.ValueChanged += Filter_Changed;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadRecords();
    }

    private void Filter_Changed(object? sender, EventArgs e) => LoadRecords();

    private void LoadRecords()
    {
        RecordFilter filter = new(
            MaterialTypeId: materialFilterComboBox.SelectedChoice<MaterialType?>()?.Id,
            From: fromPicker.SelectedDate(), To: toPicker.SelectedDate());
        records = [];
        Dialogs.TryRun(() => records = services.Records.Search(actor, filter));
        recordsGrid.DataSource = records;
        recordsGrid.ClearSelection();
        totalLabel.Text = UiText.TotalQuantity(records.Sum(record => record.QuantityKg));
    }

    private void PdfButton_Click(object? sender, EventArgs e) => Export(new PdfReportWriter());

    private void ExcelButton_Click(object? sender, EventArgs e) => Export(new ExcelReportWriter());

    private void Export(ICollectionReportWriter writer)
    {
        if (records.Count == 0)
        {
            Dialogs.Info(UiText.ReportEmpty);
            return;
        }
        CollectionReport report = new(
            fromPicker.SelectedDate(), toPicker.SelectedDate(), materialFilterComboBox.Text, actor.FullName,
            DateTime.Now, records);
        using SaveFileDialog dialog = new()
        {
            FileName = UiText.ReportFileName(report.CreatedAt),
            DefaultExt = writer.FileExtension,
            Filter = UiText.FileFilter(writer.FileExtension),
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            writer.Write(report, dialog.FileName);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Dialogs.Error($"{UiText.ReportFailed}\n\n{exception.Message}");
            return;
        }
        if (Dialogs.Confirm(UiText.ReportOpenQuestion)) OpenFile(dialog.FileName);
    }

    private static void OpenFile(string filePath)
    {
        try
        {
            using Process? process = Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }
        catch (Win32Exception exception)
        {
            Dialogs.Error($"{UiText.ReportOpenFailed}\n\n{exception.Message}");
        }
    }
}
