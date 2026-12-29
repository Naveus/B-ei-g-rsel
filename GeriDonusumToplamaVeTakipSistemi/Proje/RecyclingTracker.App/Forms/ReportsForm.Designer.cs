namespace RecyclingTracker.App.Forms;

partial class ReportsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.recordsGrid = new System.Windows.Forms.DataGridView();
        this.totalLabel = new System.Windows.Forms.Label();
        this.filterPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.fromLabel = new System.Windows.Forms.Label();
        this.fromPicker = new System.Windows.Forms.DateTimePicker();
        this.toLabel = new System.Windows.Forms.Label();
        this.toPicker = new System.Windows.Forms.DateTimePicker();
        this.materialFilterComboBox = new System.Windows.Forms.ComboBox();
        this.pdfButton = new System.Windows.Forms.Button();
        this.excelButton = new System.Windows.Forms.Button();
        this.headerPanel = new System.Windows.Forms.Panel();
        this.titleLabel = new System.Windows.Forms.Label();
        this.filterPanel.SuspendLayout();
        this.headerPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.recordsGrid)).BeginInit();
        this.SuspendLayout();
        // 
        // recordsGrid
        // 
        this.recordsGrid.RowTemplate.Height = 34;
        this.recordsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.recordsGrid.AllowUserToAddRows = false;
        this.recordsGrid.AllowUserToDeleteRows = false;
        this.recordsGrid.AllowUserToResizeRows = false;
        this.recordsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.recordsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.recordsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.recordsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        this.recordsGrid.ColumnHeadersHeight = 40;
        this.recordsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.recordsGrid.MultiSelect = false;
        this.recordsGrid.ReadOnly = true;
        this.recordsGrid.RowHeadersVisible = false;
        this.recordsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.recordsGrid.TabIndex = 1;
        this.recordsGrid.Name = "recordsGrid";
        // 
        // totalLabel
        // 
        this.totalLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.totalLabel.Size = new System.Drawing.Size(100, 40);
        this.totalLabel.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
        this.totalLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.totalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.totalLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Accent;
        this.totalLabel.Name = "totalLabel";
        // 
        // filterPanel
        // 
        this.filterPanel.Controls.Add(this.fromLabel);
        this.filterPanel.Controls.Add(this.fromPicker);
        this.filterPanel.Controls.Add(this.toLabel);
        this.filterPanel.Controls.Add(this.toPicker);
        this.filterPanel.Controls.Add(this.materialFilterComboBox);
        this.filterPanel.Controls.Add(this.pdfButton);
        this.filterPanel.Controls.Add(this.excelButton);
        this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.filterPanel.AutoSize = true;
        this.filterPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
        this.filterPanel.TabIndex = 0;
        this.filterPanel.Name = "filterPanel";
        // 
        // fromLabel
        // 
        this.fromLabel.AutoSize = true;
        this.fromLabel.Margin = new System.Windows.Forms.Padding(6, 8, 3, 3);
        this.fromLabel.Text = global::RecyclingTracker.Core.Localization.UiText.FromDate;
        this.fromLabel.Name = "fromLabel";
        // 
        // fromPicker
        // 
        this.fromPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.fromPicker.Size = new System.Drawing.Size(130, 25);
        this.fromPicker.Margin = new System.Windows.Forms.Padding(3, 4, 10, 3);
        this.fromPicker.Name = "fromPicker";
        // 
        // toLabel
        // 
        this.toLabel.AutoSize = true;
        this.toLabel.Margin = new System.Windows.Forms.Padding(6, 8, 3, 3);
        this.toLabel.Text = global::RecyclingTracker.Core.Localization.UiText.ToDate;
        this.toLabel.Name = "toLabel";
        // 
        // toPicker
        // 
        this.toPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.toPicker.Size = new System.Drawing.Size(130, 25);
        this.toPicker.Margin = new System.Windows.Forms.Padding(3, 4, 10, 3);
        this.toPicker.Name = "toPicker";
        // 
        // materialFilterComboBox
        // 
        this.materialFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.materialFilterComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.materialFilterComboBox.Size = new System.Drawing.Size(170, 25);
        this.materialFilterComboBox.Margin = new System.Windows.Forms.Padding(3, 4, 10, 3);
        this.materialFilterComboBox.Name = "materialFilterComboBox";
        // 
        // pdfButton
        // 
        this.pdfButton.Size = new System.Drawing.Size(140, 34);
        this.pdfButton.Text = global::RecyclingTracker.Core.Localization.UiText.ExportPdf;
        this.pdfButton.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Primary;
        this.pdfButton.Name = "pdfButton";
        this.pdfButton.Click += new System.EventHandler(this.PdfButton_Click);
        // 
        // excelButton
        // 
        this.excelButton.Size = new System.Drawing.Size(140, 34);
        this.excelButton.Text = global::RecyclingTracker.Core.Localization.UiText.ExportExcel;
        this.excelButton.Name = "excelButton";
        this.excelButton.Click += new System.EventHandler(this.ExcelButton_Click);
        // 
        // headerPanel
        // 
        this.headerPanel.Controls.Add(this.titleLabel);
        this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.headerPanel.Size = new System.Drawing.Size(100, 64);
        this.headerPanel.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
        this.headerPanel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Header;
        this.headerPanel.Name = "headerPanel";
        // 
        // titleLabel
        // 
        this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this.titleLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Reports;
        this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.titleLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Header;
        this.titleLabel.Name = "titleLabel";
        // 
        // ReportsForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(1100, 640);
        this.Text = global::RecyclingTracker.Core.Localization.UiText.Reports;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.ShowInTaskbar = false;
        this.Controls.Add(this.recordsGrid);
        this.Controls.Add(this.totalLabel);
        this.Controls.Add(this.filterPanel);
        this.Controls.Add(this.headerPanel);
        this.Name = "ReportsForm";
        ((System.ComponentModel.ISupportInitialize)(this.recordsGrid)).EndInit();
        this.filterPanel.ResumeLayout(false);
        this.filterPanel.PerformLayout();
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.DataGridView recordsGrid;
    private System.Windows.Forms.Label totalLabel;
    private System.Windows.Forms.FlowLayoutPanel filterPanel;
    private System.Windows.Forms.Label fromLabel;
    private System.Windows.Forms.DateTimePicker fromPicker;
    private System.Windows.Forms.Label toLabel;
    private System.Windows.Forms.DateTimePicker toPicker;
    private System.Windows.Forms.ComboBox materialFilterComboBox;
    private System.Windows.Forms.Button pdfButton;
    private System.Windows.Forms.Button excelButton;
    private System.Windows.Forms.Panel headerPanel;
    private System.Windows.Forms.Label titleLabel;
}
