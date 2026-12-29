using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Forms;

public partial class PlanningForm : BaseForm
{
    private readonly AppServices services;
    private readonly User actor;
    private readonly bool canManage;

    public PlanningForm(AppServices services, User actor)
    {
        this.services = services;
        this.actor = actor;
        canManage = Permissions.CanManageOperations(actor);
        InitializeComponent();
        recordsGrid.Configure(
            (nameof(CollectionTask.PlannedOn), UiText.PlannedOn, 90),
            (nameof(CollectionTask.BusinessName), UiText.Business, 150),
            (nameof(CollectionTask.AssignedUserName), UiText.StaffMember, 120),
            (nameof(CollectionTask.Status), UiText.Status, 90),
            (nameof(CollectionTask.Notes), UiText.Notes, 140));

        CollectionTaskStatus[] statuses = Enum.GetValues<CollectionTaskStatus>();
        statusFilterComboBox.Fill<CollectionTaskStatus?>(
            [null, .. statuses], status => status is null ? UiText.AllStatuses : UiText.Of(status.Value));
        statusComboBox.Fill(statuses, UiText.Of);
        if (canManage) FillChoices();
        else RestrictToStatus();
        statusFilterComboBox.SelectedIndexChanged += Filter_Changed;
    }

    private CollectionTask? Selected => recordsGrid.SelectedRecord<CollectionTask>();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadRecords();
    }

    private void FillChoices()
    {
        businessComboBox.Fill(services.Businesses.Search(), business => business.Name);
        staffComboBox.Fill(services.Users.GetStaff(), user => user.FullName);
    }

    private void RestrictToStatus()
    {
        titleLabel.Text = UiText.MyTasks;
        Text = UiText.MyTasks;
        Control[] managerOnly =
        [
            businessLabel, businessComboBox, staffLabel, staffComboBox, plannedOnLabel, plannedOnPicker,
            notesLabel, notesTextBox, newButton, deleteButton,
        ];
        foreach (Control control in managerOnly) control.Visible = false;
    }

    private void Filter_Changed(object? sender, EventArgs e) => LoadRecords();

    private void LoadRecords()
    {
        recordsGrid.DataSource = services.Tasks.Search(
            actor, searchTextBox.Text, statusFilterComboBox.SelectedChoice<CollectionTaskStatus?>());
        recordsGrid.ClearSelection();
        ShowSelected();
    }

    private void RecordsGrid_SelectionChanged(object? sender, EventArgs e) => ShowSelected();

    private void ShowSelected()
    {
        CollectionTask? task = Selected;
        CollectionTaskStatus currentStatus = task?.Status ?? CollectionTaskStatus.Assigned;
        statusComboBox.SelectChoice<CollectionTaskStatus>(status => status == currentStatus);
        deleteButton.Enabled = task is not null;
        saveButton.Enabled = canManage || task is not null;
        string emptyText = canManage ? UiText.NewEntry : UiText.NoTaskSelected;
        modeLabel.Text = task is null ? emptyText : UiText.Editing(UiText.TaskTitle(task));
        if (!canManage) return;

        businessComboBox.SelectChoice<Business>(business => business.Id == task?.BusinessId);
        staffComboBox.SelectChoice<User>(user => user.Id == task?.AssignedUserId);
        plannedOnPicker.SetDate(task?.PlannedOn ?? DateOnly.FromDateTime(DateTime.Today));
        notesTextBox.Text = task?.Notes;
    }

    private void NewButton_Click(object? sender, EventArgs e)
    {
        recordsGrid.ClearSelection();
        businessComboBox.Focus();
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (Dialogs.TryRun(Save)) LoadRecords();
    }

    private void Save()
    {
        CollectionTask? task = Selected;
        CollectionTaskStatus status = statusComboBox.SelectedChoice<CollectionTaskStatus>();
        if (!canManage)
        {
            if (task is not null) services.Tasks.SetStatus(actor, task.Id, status);
            return;
        }

        CollectionTaskInput input = new(
            businessComboBox.SelectedChoice<Business>()?.Id ?? 0, staffComboBox.SelectedChoice<User>()?.Id ?? 0,
            plannedOnPicker.SelectedDate(), status, notesTextBox.Text);
        if (task is null) services.Tasks.Add(actor, input);
        else services.Tasks.Update(actor, task.Id, input);
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (Selected is not CollectionTask task || !Dialogs.Confirm(UiText.ConfirmDelete)) return;
        if (Dialogs.TryRun(() => services.Tasks.Delete(actor, task.Id))) LoadRecords();
    }
}
