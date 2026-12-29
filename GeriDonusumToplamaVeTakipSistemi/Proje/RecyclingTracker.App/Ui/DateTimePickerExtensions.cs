namespace RecyclingTracker.App.Ui;

public static class DateTimePickerExtensions
{
    public static DateOnly SelectedDate(this DateTimePicker picker) => DateOnly.FromDateTime(picker.Value);

    public static DateOnly? OptionalDate(this DateTimePicker picker) => picker.Checked ? picker.SelectedDate() : null;

    public static void SetDate(this DateTimePicker picker, DateOnly date) =>
        picker.Value = date.ToDateTime(TimeOnly.MinValue);
}
