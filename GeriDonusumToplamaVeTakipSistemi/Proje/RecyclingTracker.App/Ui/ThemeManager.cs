using RecyclingTracker.Core.Domain;

namespace RecyclingTracker.App.Ui;

public static class ThemeTags
{
    public const string Header = "header";
    public const string Primary = "primary";
    public const string Danger = "danger";
    public const string Card = "card";
    public const string Accent = "accent";
    public const string Muted = "muted";
}

public static class ThemeManager
{
    private sealed record Palette(
        Color Background, Color Surface, Color Text, Color Muted, Color Border, Color Danger, Color Selection,
        Color OnAccent);

    private static readonly Palette Light = new(
        Background: Color.FromArgb(243, 246, 244), Surface: Color.White, Text: Color.FromArgb(24, 32, 28),
        Muted: Color.FromArgb(82, 95, 88), Border: Color.FromArgb(200, 210, 204),
        Danger: Color.FromArgb(180, 35, 35), Selection: Color.FromArgb(217, 231, 223), OnAccent: Color.White);

    private static readonly Palette Dark = new(
        Background: Color.FromArgb(20, 25, 23), Surface: Color.FromArgb(32, 39, 36), Text: Color.FromArgb(234, 240, 237),
        Muted: Color.FromArgb(168, 182, 175), Border: Color.FromArgb(70, 82, 76),
        Danger: Color.FromArgb(255, 145, 145), Selection: Color.FromArgb(56, 72, 64),
        OnAccent: Color.FromArgb(15, 22, 19));

    private static Palette palette = Light;
    private static Color accentColor = GetAccent(AppTheme.Light, AccentColor.Green);

    public static void Use(AppTheme theme, AccentColor accent)
    {
        palette = theme == AppTheme.Dark ? Dark : Light;
        accentColor = GetAccent(theme, accent);
    }

    public static void Apply(Control control)
    {
        switch (control)
        {
            case Button button: StyleButton(button); break;
            case DataGridView grid: StyleGrid(grid); break;
            case TextBox or ComboBox or NumericUpDown: SetColors(control, palette.Surface, palette.Text); break;
            case Label: SetColors(control, Color.Transparent, GetLabelColor(control)); break;
            case Form or Panel: SetColors(control, GetPanelColor(control), palette.Text); break;
        }
        foreach (Control child in control.Controls) Apply(child);
    }

    private static Color GetAccent(AppTheme theme, AccentColor accent) => (theme, accent) switch
    {
        (AppTheme.Light, AccentColor.Green) => Color.FromArgb(22, 101, 52),
        (AppTheme.Light, AccentColor.Blue) => Color.FromArgb(30, 64, 175),
        (AppTheme.Light, AccentColor.Purple) => Color.FromArgb(107, 33, 168),
        (AppTheme.Dark, AccentColor.Green) => Color.FromArgb(134, 239, 172),
        (AppTheme.Dark, AccentColor.Blue) => Color.FromArgb(147, 197, 253),
        (AppTheme.Dark, AccentColor.Purple) => Color.FromArgb(216, 180, 254),
        _ => throw new ArgumentOutOfRangeException(nameof(accent)),
    };

    private static void SetColors(Control control, Color background, Color foreground)
    {
        control.BackColor = background;
        control.ForeColor = foreground;
    }

    private static Color GetPanelColor(Control panel) => panel.Tag switch
    {
        ThemeTags.Header => accentColor,
        ThemeTags.Card => palette.Surface,
        _ => palette.Background,
    };

    private static Color GetLabelColor(Control label) => label.Tag switch
    {
        ThemeTags.Header => palette.OnAccent,
        ThemeTags.Accent => accentColor,
        ThemeTags.Muted => palette.Muted,
        _ => palette.Text,
    };

    private static void StyleButton(Button button)
    {
        bool isPrimary = button.Tag is ThemeTags.Primary;
        Color foreground = button.Tag is ThemeTags.Danger ? palette.Danger : palette.Text;
        SetColors(button, isPrimary ? accentColor : palette.Surface, isPrimary ? palette.OnAccent : foreground);
        button.FlatStyle = FlatStyle.Flat;
        button.Cursor = Cursors.Hand;
        button.FlatAppearance.BorderColor = isPrimary ? accentColor : palette.Border;
        button.FlatAppearance.MouseOverBackColor = isPrimary ? ControlPaint.Dark(accentColor, 0.05f) : palette.Selection;
    }

    private static void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = palette.Surface;
        grid.GridColor = palette.Border;
        StyleCells(grid.DefaultCellStyle, palette.Surface, palette.Text, palette.Selection);
        StyleCells(grid.ColumnHeadersDefaultCellStyle, palette.Background, palette.Muted, palette.Background);
    }

    private static void StyleCells(DataGridViewCellStyle style, Color background, Color foreground, Color selection)
    {
        style.BackColor = background;
        style.ForeColor = foreground;
        style.SelectionBackColor = selection;
        style.SelectionForeColor = foreground;
    }
}
