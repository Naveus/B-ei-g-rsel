using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Data;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Forms;

public partial class LoginForm : BaseForm
{
    private readonly UserRepository users;

    public LoginForm(UserRepository users)
    {
        this.users = users;
        InitializeComponent();
    }

    public User? SignedInUser { get; private set; }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        SignedInUser = users.Authenticate(usernameTextBox.Text, passwordTextBox.Text);
        if (SignedInUser is not null)
        {
            Close();
            return;
        }
        Dialogs.Error(UiText.LoginFailed);
        passwordTextBox.Clear();
        passwordTextBox.Focus();
    }
}
