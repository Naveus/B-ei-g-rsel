using System.Globalization;
using Microsoft.Data.Sqlite;
using PdfSharp.Fonts;
using RecyclingTracker.App.Forms;
using RecyclingTracker.App.Ui;
using RecyclingTracker.Core.Data;
using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App;

internal static class Program
{
    private const string DatabaseFileName = "RecyclingTracker.db";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        CultureInfo.CurrentCulture = UiText.Culture;
        CultureInfo.CurrentUICulture = UiText.Culture;
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        Application.ThreadException += (_, args) =>
            Dialogs.Error($"{UiText.UnexpectedError}\n\n{args.Exception.Message}");

        try
        {
            Database database = new(Path.Combine(AppContext.BaseDirectory, DatabaseFileName));
            database.Initialize();
            Run(new AppServices(database));
        }
        catch (SqliteException exception)
        {
            Dialogs.Error($"{UiText.DatabaseFailed}\n\n{exception.Message}");
        }
    }

    private static void Run(AppServices services)
    {
        if (!IsAccepted(new WelcomeForm())) return;
        if (!services.Users.HasAnyUser() && !IsAccepted(new FirstAdminForm(services.Users))) return;

        while (SignIn(services.Users) is User user)
        {
            ThemeManager.Use(user.Theme, user.Accent);
            using MainMenuForm mainMenu = new(services, user);
            Application.Run(mainMenu);
            if (!mainMenu.SignedOut) return;
            ThemeManager.Use(AppTheme.Light, AccentColor.Green);
        }
    }

    private static User? SignIn(UserRepository users)
    {
        using LoginForm login = new(users);
        login.ShowDialog();
        return login.SignedInUser;
    }

    private static bool IsAccepted(Form form)
    {
        using (form) return form.ShowDialog() == DialogResult.OK;
    }
}
