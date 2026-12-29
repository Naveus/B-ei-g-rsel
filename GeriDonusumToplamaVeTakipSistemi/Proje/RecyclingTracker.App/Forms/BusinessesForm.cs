using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Data;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Forms;

public partial class BusinessesForm : BaseForm
{
    private readonly BusinessRepository businesses;
    private readonly User actor;

    public BusinessesForm(BusinessRepository businesses, User actor)
    {
        this.businesses = businesses;
        this.actor = actor;
        InitializeComponent();
        recordsGrid.Configure(
            (nameof(Business.Name), UiText.Business, 150),
            (nameof(Business.ContactName), UiText.ContactName, 110),
            (nameof(Business.Phone), UiText.PhoneColumn, 90),
            (nameof(Business.Address), UiText.AddressColumn, 170));
    }

    private Business? Selected => recordsGrid.SelectedRecord<Business>();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadRecords();
    }

    private void Filter_Changed(object? sender, EventArgs e) => LoadRecords();

    private void LoadRecords()
    {
        recordsGrid.DataSource = businesses.Search(searchTextBox.Text);
        recordsGrid.ClearSelection();
        ShowSelected();
    }

    private void RecordsGrid_SelectionChanged(object? sender, EventArgs e) => ShowSelected();

    private void ShowSelected()
    {
        Business? business = Selected;
        modeLabel.Text = business is null ? UiText.NewEntry : UiText.Editing(business.Name);
        nameTextBox.Text = business?.Name;
        contactTextBox.Text = business?.ContactName;
        phoneTextBox.Text = business?.Phone;
        addressTextBox.Text = business?.Address;
        deleteButton.Enabled = business is not null;
    }

    private void NewButton_Click(object? sender, EventArgs e)
    {
        recordsGrid.ClearSelection();
        nameTextBox.Focus();
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        long? id = Selected?.Id;
        Business business = new(
            id ?? 0, nameTextBox.Text, contactTextBox.Text, phoneTextBox.Text, addressTextBox.Text);
        bool saved = Dialogs.TryRun(() =>
        {
            if (id is null) businesses.Add(actor, business);
            else businesses.Update(actor, business);
        });
        if (saved) LoadRecords();
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (Selected is not Business business || !Dialogs.Confirm(UiText.ConfirmDelete)) return;
        if (Dialogs.TryRun(() => businesses.Delete(actor, business.Id))) LoadRecords();
    }
}
