using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Data;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Forms;

public partial class SettingsForm : BaseForm
{
    private readonly UserRepository users;
    private readonly User user;

    public SettingsForm(UserRepository users, User user)
    {
        this.users = users;
        this.user = user;
        InitializeComponent();
        themeComboBox.Fill(Enum.GetValues<AppTheme>(), UiText.Of);
        themeComboBox.SelectChoice<AppTheme>(theme => theme == user.Theme);
        accentComboBox.Fill(Enum.GetValues<AccentColor>(), UiText.Of);
        accentComboBox.SelectChoice<AccentColor>(accent => accent == user.Accent);
    }

    private void SaveAppearanceButton_Click(object? sender, EventArgs e)
    {
        AppTheme theme = themeComboBox.SelectedChoice<AppTheme>();
        AccentColor accent = accentComboBox.SelectedChoice<AccentColor>();
        users.SetAppearance(user.Id, theme, accent);
        ThemeManager.Use(theme, accent);
        ThemeManager.Apply(this);
        Dialogs.Info(UiText.AppearanceSaved);
    }

    private void ChangePasswordButton_Click(object? sender, EventArgs e)
    {
        if (newPasswordTextBox.Text != newPasswordRepeatTextBox.Text)
        {
            Dialogs.Error(UiText.PasswordsDiffer);
            return;
        }
        if (!Dialogs.TryRun(() => users.ChangePassword(user, currentPasswordTextBox.Text, newPasswordTextBox.Text)))
        {
            return;
        }
        currentPasswordTextBox.Clear();
        newPasswordTextBox.Clear();
        newPasswordRepeatTextBox.Clear();
        Dialogs.Info(UiText.PasswordChanged);
    }
}
