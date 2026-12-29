namespace RecyclingTracker.App.Ui;

public static class ComboBoxExtensions
{
    private sealed record Choice<T>(T Value, string Text)
    {
        public override string ToString() => Text;
    }

    public static void Fill<T>(this ComboBox comboBox, IEnumerable<T> values, Func<T, string> getText)
    {
        comboBox.Items.Clear();
        foreach (T value in values) comboBox.Items.Add(new Choice<T>(value, getText(value)));
        if (comboBox.Items.Count > 0) comboBox.SelectedIndex = 0;
    }

    public static T? SelectedChoice<T>(this ComboBox comboBox) =>
        comboBox.SelectedItem is Choice<T> choice ? choice.Value : default;

    public static void SelectChoice<T>(this ComboBox comboBox, Func<T, bool> matches) =>
        comboBox.SelectedItem = comboBox.Items.Cast<Choice<T>>().FirstOrDefault(choice => matches(choice.Value));
}
