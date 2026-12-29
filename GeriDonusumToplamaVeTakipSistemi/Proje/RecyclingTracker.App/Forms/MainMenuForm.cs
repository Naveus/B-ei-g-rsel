using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Forms;

public partial class MainMenuForm : BaseForm
{
    private readonly AppServices services;
    private User user;

    public MainMenuForm(AppServices services, User user)
    {
        this.services = services;
        this.user = user;
        InitializeComponent();
        bool canManage = Permissions.CanManageOperations(user);
        usersButton.Visible = canManage;
        businessesButton.Visible = canManage;
        materialsButton.Visible = canManage;
        reportsButton.Visible = canManage;
        if (!canManage) planningButton.Text = UiText.MyTasks;
        ShowSummary();
    }

    public bool SignedOut { get; private set; }

    private void UsersButton_Click(object? sender, EventArgs e) => Open(new UsersForm(services.Users, user));

    private void BusinessesButton_Click(object? sender, EventArgs e) =>
        Open(new BusinessesForm(services.Businesses, user));

    private void MaterialsButton_Click(object? sender, EventArgs e) => Open(new MaterialsForm(services.Materials, user));

    private void PlanningButton_Click(object? sender, EventArgs e) => Open(new PlanningForm(services, user));

    private void RecordsButton_Click(object? sender, EventArgs e) => Open(new RecordsForm(services, user));

    private void ReportsButton_Click(object? sender, EventArgs e) => Open(new ReportsForm(services, user));

    private void SettingsButton_Click(object? sender, EventArgs e)
    {
        Open(new SettingsForm(services.Users, user));
        ThemeManager.Apply(this);
    }

    private void SignOutButton_Click(object? sender, EventArgs e)
    {
        SignedOut = true;
        Close();
    }

    private void Open(Form form)
    {
        using (form) form.ShowDialog(this);
        user = services.Users.Get(user.Id);
        ShowSummary();
    }

    private void ShowSummary()
    {
        DashboardSummary summary = services.Records.GetSummary(user, DateOnly.FromDateTime(DateTime.Today));
        userLabel.Text = UiText.SignedInAs(user);
        openTasksValueLabel.Text = summary.OpenTasks.ToString(UiText.Culture);
        completedTasksValueLabel.Text = summary.CompletedTasks.ToString(UiText.Culture);
        collectedValueLabel.Text = UiText.Quantity(summary.CollectedThisMonthKg);
    }
}
