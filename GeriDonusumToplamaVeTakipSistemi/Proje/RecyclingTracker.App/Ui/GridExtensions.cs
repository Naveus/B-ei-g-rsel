using RecyclingTracker.Core.Domain;
using RecyclingTracker.Core.Localization;

namespace RecyclingTracker.App.Ui;

public static class GridExtensions
{
    public static void Configure(this DataGridView grid, params (string Property, string Header, int Weight)[] columns)
    {
        grid.AutoGenerateColumns = false;
        foreach ((string property, string header, int weight) in columns)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = property, DataPropertyName = property, HeaderText = header, FillWeight = weight,
            });
        }
        grid.CellFormatting += FormatCell;
    }

    public static T? SelectedRecord<T>(this DataGridView grid) where T : class =>
        grid.SelectedRows.Count == 1 ? grid.SelectedRows[0].DataBoundItem as T : null;

    private static void FormatCell(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        string? text = e.Value switch
        {
            DateOnly date => UiText.Date(date),
            decimal quantity => UiText.Quantity(quantity),
            CollectionTaskStatus status => UiText.Of(status),
            UserRole role => UiText.Of(role),
            _ => null,
        };
        if (text is null) return;
        e.Value = text;
        e.FormattingApplied = true;
    }
}
