using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Data;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Forms;

public partial class MaterialsForm : BaseForm
{
    private readonly MaterialTypeRepository materials;
    private readonly User actor;

    public MaterialsForm(MaterialTypeRepository materials, User actor)
    {
        this.materials = materials;
        this.actor = actor;
        InitializeComponent();
        recordsGrid.Configure(
            (nameof(MaterialType.Name), UiText.Material, 100),
            (nameof(MaterialType.Description), UiText.Description, 220));
    }

    private MaterialType? Selected => recordsGrid.SelectedRecord<MaterialType>();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadRecords();
    }

    private void Filter_Changed(object? sender, EventArgs e) => LoadRecords();

    private void LoadRecords()
    {
        recordsGrid.DataSource = materials.Search(searchTextBox.Text);
        recordsGrid.ClearSelection();
        ShowSelected();
    }

    private void RecordsGrid_SelectionChanged(object? sender, EventArgs e) => ShowSelected();

    private void ShowSelected()
    {
        MaterialType? material = Selected;
        modeLabel.Text = material is null ? UiText.NewEntry : UiText.Editing(material.Name);
        nameTextBox.Text = material?.Name;
        descriptionTextBox.Text = material?.Description;
        deleteButton.Enabled = material is not null;
    }

    private void NewButton_Click(object? sender, EventArgs e)
    {
        recordsGrid.ClearSelection();
        nameTextBox.Focus();
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        long? id = Selected?.Id;
        MaterialType material = new(id ?? 0, nameTextBox.Text, descriptionTextBox.Text);
        bool saved = Dialogs.TryRun(() =>
        {
            if (id is null) materials.Add(actor, material);
            else materials.Update(actor, material);
        });
        if (saved) LoadRecords();
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (Selected is not MaterialType material || !Dialogs.Confirm(UiText.ConfirmDelete)) return;
        if (Dialogs.TryRun(() => materials.Delete(actor, material.Id))) LoadRecords();
    }
}
