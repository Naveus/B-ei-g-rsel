using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Forms;

public partial class RecordsForm : BaseForm
{
    private readonly AppServices services;
    private readonly User actor;

    public RecordsForm(AppServices services, User actor)
    {
        this.services = services;
        this.actor = actor;
        InitializeComponent();
        recordsGrid.Configure(
            (nameof(CollectionRecord.CollectedOn), UiText.CollectedOn, 80),
            (nameof(CollectionRecord.BusinessName), UiText.Business, 140),
            (nameof(CollectionRecord.MaterialName), UiText.Material, 100),
            (nameof(CollectionRecord.QuantityKg), UiText.QuantityKg, 80),
            (nameof(CollectionRecord.CollectedBy), UiText.StaffMember, 110),
            (nameof(CollectionRecord.Notes), UiText.Notes, 120));

        List<MaterialType> materials = services.Materials.Search();
        materialFilterComboBox.Fill<MaterialType?>(
            [null, .. materials], material => material?.Name ?? UiText.AllMaterials);
        materialComboBox.Fill(materials, material => material.Name);
        taskComboBox.Fill(
            services.Tasks.Search(actor).Where(task => task.Status != CollectionTaskStatus.Cancelled), UiText.TaskTitle);
        materialFilterComboBox.SelectedIndexChanged += Filter_Changed;
        fromPicker.ValueChanged += Filter_Changed;
        toPicker.ValueChanged += Filter_Changed;
    }

    private CollectionRecord? Selected => recordsGrid.SelectedRecord<CollectionRecord>();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadRecords();
    }

    private void Filter_Changed(object? sender, EventArgs e) => LoadRecords();

    private void LoadRecords()
    {
        RecordFilter filter = new(
            searchTextBox.Text, materialFilterComboBox.SelectedChoice<MaterialType?>()?.Id,
            fromPicker.OptionalDate(), toPicker.OptionalDate());
        List<CollectionRecord> records = [];
        Dialogs.TryRun(() => records = services.Records.Search(actor, filter));
        recordsGrid.DataSource = records;
        recordsGrid.ClearSelection();
        totalLabel.Text = UiText.TotalQuantity(records.Sum(record => record.QuantityKg));
        ShowSelected();
    }

    private void RecordsGrid_SelectionChanged(object? sender, EventArgs e) => ShowSelected();

    private void ShowSelected()
    {
        CollectionRecord? record = Selected;
        modeLabel.Text = record is null ? UiText.NewEntry : UiText.Editing(record.BusinessName);
        taskComboBox.SelectChoice<CollectionTask>(task => task.Id == record?.TaskId);
        materialComboBox.SelectChoice<MaterialType>(material => material.Id == record?.MaterialTypeId);
        collectedOnPicker.SetDate(record?.CollectedOn ?? DateOnly.FromDateTime(DateTime.Today));
        quantityInput.Value = record?.QuantityKg ?? 0;
        notesTextBox.Text = record?.Notes;
        deleteButton.Enabled = record is not null;
    }

    private void NewButton_Click(object? sender, EventArgs e)
    {
        recordsGrid.ClearSelection();
        taskComboBox.Focus();
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        CollectionRecordInput input = new(
            taskComboBox.SelectedChoice<CollectionTask>()?.Id ?? 0,
            materialComboBox.SelectedChoice<MaterialType>()?.Id ?? 0,
            collectedOnPicker.SelectedDate(), quantityInput.Value, notesTextBox.Text);
        bool saved = Dialogs.TryRun(() =>
        {
            if (Selected is CollectionRecord record) services.Records.Update(actor, record.Id, input);
            else services.Records.Add(actor, input);
        });
        if (saved) LoadRecords();
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (Selected is not CollectionRecord record || !Dialogs.Confirm(UiText.ConfirmDelete)) return;
        if (Dialogs.TryRun(() => services.Records.Delete(actor, record.Id))) LoadRecords();
    }
}
