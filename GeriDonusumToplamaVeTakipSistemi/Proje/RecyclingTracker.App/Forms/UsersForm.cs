using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Data;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Forms;

public partial class UsersForm : BaseForm
{
    private readonly UserRepository users;
    private readonly User actor;

    public UsersForm(UserRepository users, User actor)
    {
        this.users = users;
        this.actor = actor;
        InitializeComponent();
        recordsGrid.Configure(
            (nameof(User.FullName), UiText.FullNameColumn, 150),
            (nameof(User.Username), UiText.UsernameColumn, 120),
            (nameof(User.Role), UiText.Role, 90));
        roleComboBox.Fill(Permissions.ManageableRoles(actor), UiText.Of);
    }

    private User? Selected => recordsGrid.SelectedRecord<User>();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadRecords();
    }

    private void Filter_Changed(object? sender, EventArgs e) => LoadRecords();

    private void LoadRecords()
    {
        recordsGrid.DataSource = users.SearchManageable(actor, searchTextBox.Text);
        recordsGrid.ClearSelection();
        ShowSelected();
    }

    private void RecordsGrid_SelectionChanged(object? sender, EventArgs e) => ShowSelected();

    private void ShowSelected()
    {
        User? user = Selected;
        modeLabel.Text = user is null ? UiText.NewEntry : UiText.Editing(user.FullName);
        fullNameTextBox.Text = user?.FullName;
        usernameTextBox.Text = user?.Username;
        passwordTextBox.Clear();
        UserRole role = user?.Role ?? UserRole.Staff;
        roleComboBox.SelectChoice<UserRole>(choice => choice == role);
        deleteButton.Enabled = user is not null;
    }

    private void NewButton_Click(object? sender, EventArgs e)
    {
        recordsGrid.ClearSelection();
        fullNameTextBox.Focus();
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        UserRole role = roleComboBox.SelectedChoice<UserRole>();
        bool saved = Dialogs.TryRun(() =>
        {
            if (Selected is User user)
            {
                User changed = user with
                {
                    FullName = fullNameTextBox.Text, Username = usernameTextBox.Text, Role = role,
                };
                users.Update(actor, changed, passwordTextBox.Text);
                return;
            }
            users.Add(actor, fullNameTextBox.Text, usernameTextBox.Text, passwordTextBox.Text, role);
        });
        if (saved) LoadRecords();
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (Selected is not User user || !Dialogs.Confirm(UiText.ConfirmDelete)) return;
        if (Dialogs.TryRun(() => users.Delete(actor, user.Id))) LoadRecords();
    }
}
