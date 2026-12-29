using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Ui;

public static class Dialogs
{
    public static void Info(string message) => Show(message, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Error(string message) => Show(message, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Confirm(string message) =>
        Show(message, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    // Returns false after telling the user which rule was broken.
    public static bool TryRun(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (DomainException exception)
        {
            Error(UiText.Of(exception.Error));
            return false;
        }
    }

    private static DialogResult Show(string message, MessageBoxButtons buttons, MessageBoxIcon icon) =>
        MessageBox.Show(message, UiText.AppName, buttons, icon);
}
