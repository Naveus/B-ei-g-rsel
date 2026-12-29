using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Data;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Forms;

public partial class FirstAdminForm : BaseForm
{
    private readonly UserRepository users;

    public FirstAdminForm(UserRepository users)
    {
        this.users = users;
        InitializeComponent();
    }

    private void CreateButton_Click(object? sender, EventArgs e)
    {
        if (passwordTextBox.Text != passwordRepeatTextBox.Text)
        {
            Dialogs.Error(UiText.PasswordsDiffer);
            return;
        }
        if (Dialogs.TryRun(() => users.AddFirstAdmin(fullNameTextBox.Text, usernameTextBox.Text, passwordTextBox.Text)))
        {
            DialogResult = DialogResult.OK;
        }
    }
}
