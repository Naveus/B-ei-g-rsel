namespace RecyclingTracker.App.Forms;

partial class RecordsForm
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
        this.searchLabel = new System.Windows.Forms.Label();
        this.searchTextBox = new System.Windows.Forms.TextBox();
        this.materialFilterComboBox = new System.Windows.Forms.ComboBox();
        this.fromLabel = new System.Windows.Forms.Label();
        this.fromPicker = new System.Windows.Forms.DateTimePicker();
        this.toLabel = new System.Windows.Forms.Label();
        this.toPicker = new System.Windows.Forms.DateTimePicker();
        this.editorPanel = new System.Windows.Forms.Panel();
        this.editorTable = new System.Windows.Forms.TableLayoutPanel();
        this.modeLabel = new System.Windows.Forms.Label();
        this.taskLabel = new System.Windows.Forms.Label();
        this.taskComboBox = new System.Windows.Forms.ComboBox();
        this.materialLabel = new System.Windows.Forms.Label();
        this.materialComboBox = new System.Windows.Forms.ComboBox();
        this.collectedOnLabel = new System.Windows.Forms.Label();
        this.collectedOnPicker = new System.Windows.Forms.DateTimePicker();
        this.quantityLabel = new System.Windows.Forms.Label();
        this.quantityInput = new System.Windows.Forms.NumericUpDown();
        this.notesLabel = new System.Windows.Forms.Label();
        this.notesTextBox = new System.Windows.Forms.TextBox();
        this.saveButton = new System.Windows.Forms.Button();
        this.newButton = new System.Windows.Forms.Button();
        this.deleteButton = new System.Windows.Forms.Button();
        this.headerPanel = new System.Windows.Forms.Panel();
        this.titleLabel = new System.Windows.Forms.Label();
        this.filterPanel.SuspendLayout();
        this.editorPanel.SuspendLayout();
        this.editorTable.SuspendLayout();
        this.headerPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.recordsGrid)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.quantityInput)).BeginInit();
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
        this.recordsGrid.SelectionChanged += new System.EventHandler(this.RecordsGrid_SelectionChanged);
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
        this.filterPanel.Controls.Add(this.searchLabel);
        this.filterPanel.Controls.Add(this.searchTextBox);
        this.filterPanel.Controls.Add(this.materialFilterComboBox);
        this.filterPanel.Controls.Add(this.fromLabel);
        this.filterPanel.Controls.Add(this.fromPicker);
        this.filterPanel.Controls.Add(this.toLabel);
        this.filterPanel.Controls.Add(this.toPicker);
        this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.filterPanel.AutoSize = true;
        this.filterPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
        this.filterPanel.TabIndex = 0;
        this.filterPanel.Name = "filterPanel";
        // 
        // searchLabel
        // 
        this.searchLabel.AutoSize = true;
        this.searchLabel.Margin = new System.Windows.Forms.Padding(6, 8, 3, 3);
        this.searchLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Search;
        this.searchLabel.Name = "searchLabel";
        // 
        // searchTextBox
        // 
        this.searchTextBox.Size = new System.Drawing.Size(200, 25);
        this.searchTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 10, 3);
        this.searchTextBox.Name = "searchTextBox";
        this.searchTextBox.TextChanged += new System.EventHandler(this.Filter_Changed);
        // 
        // materialFilterComboBox
        // 
        this.materialFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.materialFilterComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.materialFilterComboBox.Size = new System.Drawing.Size(170, 25);
        this.materialFilterComboBox.Margin = new System.Windows.Forms.Padding(3, 4, 10, 3);
        this.materialFilterComboBox.Name = "materialFilterComboBox";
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
        this.fromPicker.ShowCheckBox = true;
        this.fromPicker.Checked = false;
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
        this.toPicker.ShowCheckBox = true;
        this.toPicker.Checked = false;
        this.toPicker.Name = "toPicker";
        // 
        // editorPanel
        // 
        this.editorPanel.Controls.Add(this.editorTable);
        this.editorPanel.Dock = System.Windows.Forms.DockStyle.Right;
        this.editorPanel.Size = new System.Drawing.Size(340, 100);
        this.editorPanel.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
        this.editorPanel.AutoScroll = true;
        this.editorPanel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Card;
        this.editorPanel.TabIndex = 2;
        this.editorPanel.Name = "editorPanel";
        // 
        // editorTable
        // 
        this.editorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.editorTable.Controls.Add(this.modeLabel, 0, 0);
        this.editorTable.Controls.Add(this.taskLabel, 0, 1);
        this.editorTable.Controls.Add(this.taskComboBox, 0, 2);
        this.editorTable.Controls.Add(this.materialLabel, 0, 3);
        this.editorTable.Controls.Add(this.materialComboBox, 0, 4);
        this.editorTable.Controls.Add(this.collectedOnLabel, 0, 5);
        this.editorTable.Controls.Add(this.collectedOnPicker, 0, 6);
        this.editorTable.Controls.Add(this.quantityLabel, 0, 7);
        this.editorTable.Controls.Add(this.quantityInput, 0, 8);
        this.editorTable.Controls.Add(this.notesLabel, 0, 9);
        this.editorTable.Controls.Add(this.notesTextBox, 0, 10);
        this.editorTable.Controls.Add(this.saveButton, 0, 11);
        this.editorTable.Controls.Add(this.newButton, 0, 12);
        this.editorTable.Controls.Add(this.deleteButton, 0, 13);
        this.editorTable.Dock = System.Windows.Forms.DockStyle.Top;
        this.editorTable.AutoSize = true;
        this.editorTable.ColumnCount = 1;
        this.editorTable.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Card;
        this.editorTable.Name = "editorTable";
        // 
        // modeLabel
        // 
        this.modeLabel.TabIndex = 0;
        this.modeLabel.AutoSize = true;
        this.modeLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.modeLabel.Text = global::RecyclingTracker.Core.Localization.UiText.NewEntry;
        this.modeLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.modeLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Accent;
        this.modeLabel.MaximumSize = new System.Drawing.Size(280, 0);
        this.modeLabel.Name = "modeLabel";
        // 
        // taskLabel
        // 
        this.taskLabel.TabIndex = 1;
        this.taskLabel.AutoSize = true;
        this.taskLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.taskLabel.Text = global::RecyclingTracker.Core.Localization.UiText.CollectionTask;
        this.taskLabel.Name = "taskLabel";
        // 
        // taskComboBox
        // 
        this.taskComboBox.TabIndex = 2;
        this.taskComboBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.taskComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.taskComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.taskComboBox.Name = "taskComboBox";
        // 
        // materialLabel
        // 
        this.materialLabel.TabIndex = 3;
        this.materialLabel.AutoSize = true;
        this.materialLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.materialLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Material;
        this.materialLabel.Name = "materialLabel";
        // 
        // materialComboBox
        // 
        this.materialComboBox.TabIndex = 4;
        this.materialComboBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.materialComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.materialComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.materialComboBox.Name = "materialComboBox";
        // 
        // collectedOnLabel
        // 
        this.collectedOnLabel.TabIndex = 5;
        this.collectedOnLabel.AutoSize = true;
        this.collectedOnLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.collectedOnLabel.Text = global::RecyclingTracker.Core.Localization.UiText.CollectedOn;
        this.collectedOnLabel.Name = "collectedOnLabel";
        // 
        // collectedOnPicker
        // 
        this.collectedOnPicker.TabIndex = 6;
        this.collectedOnPicker.Dock = System.Windows.Forms.DockStyle.Top;
        this.collectedOnPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.collectedOnPicker.Name = "collectedOnPicker";
        // 
        // quantityLabel
        // 
        this.quantityLabel.TabIndex = 7;
        this.quantityLabel.AutoSize = true;
        this.quantityLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.quantityLabel.Text = global::RecyclingTracker.Core.Localization.UiText.QuantityKg;
        this.quantityLabel.Name = "quantityLabel";
        // 
        // quantityInput
        // 
        this.quantityInput.TabIndex = 8;
        this.quantityInput.Dock = System.Windows.Forms.DockStyle.Top;
        this.quantityInput.DecimalPlaces = 2;
        this.quantityInput.Maximum = 1000000M;
        this.quantityInput.ThousandsSeparator = true;
        this.quantityInput.Name = "quantityInput";
        // 
        // notesLabel
        // 
        this.notesLabel.TabIndex = 9;
        this.notesLabel.AutoSize = true;
        this.notesLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.notesLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Notes;
        this.notesLabel.Name = "notesLabel";
        // 
        // notesTextBox
        // 
        this.notesTextBox.TabIndex = 10;
        this.notesTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.notesTextBox.Multiline = true;
        this.notesTextBox.Size = new System.Drawing.Size(280, 76);
        this.notesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.notesTextBox.Name = "notesTextBox";
        // 
        // saveButton
        // 
        this.saveButton.TabIndex = 11;
        this.saveButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.saveButton.Size = new System.Drawing.Size(280, 38);
        this.saveButton.Margin = new System.Windows.Forms.Padding(3, 16, 3, 0);
        this.saveButton.Text = global::RecyclingTracker.Core.Localization.UiText.Save;
        this.saveButton.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Primary;
        this.saveButton.Name = "saveButton";
        this.saveButton.Click += new System.EventHandler(this.SaveButton_Click);
        // 
        // newButton
        // 
        this.newButton.TabIndex = 12;
        this.newButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.newButton.Size = new System.Drawing.Size(280, 38);
        this.newButton.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
        this.newButton.Text = global::RecyclingTracker.Core.Localization.UiText.New;
        this.newButton.Name = "newButton";
        this.newButton.Click += new System.EventHandler(this.NewButton_Click);
        // 
        // deleteButton
        // 
        this.deleteButton.TabIndex = 13;
        this.deleteButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.deleteButton.Size = new System.Drawing.Size(280, 38);
        this.deleteButton.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
        this.deleteButton.Text = global::RecyclingTracker.Core.Localization.UiText.Delete;
        this.deleteButton.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Danger;
        this.deleteButton.Name = "deleteButton";
        this.deleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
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
        this.titleLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Records;
        this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.titleLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Header;
        this.titleLabel.Name = "titleLabel";
        // 
        // RecordsForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(1240, 640);
        this.Text = global::RecyclingTracker.Core.Localization.UiText.Records;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.ShowInTaskbar = false;
        this.AcceptButton = this.saveButton;
        this.Controls.Add(this.recordsGrid);
        this.Controls.Add(this.totalLabel);
        this.Controls.Add(this.filterPanel);
        this.Controls.Add(this.editorPanel);
        this.Controls.Add(this.headerPanel);
        this.Name = "RecordsForm";
        ((System.ComponentModel.ISupportInitialize)(this.recordsGrid)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.quantityInput)).EndInit();
        this.filterPanel.ResumeLayout(false);
        this.filterPanel.PerformLayout();
        this.editorPanel.ResumeLayout(false);
        this.editorPanel.PerformLayout();
        this.editorTable.ResumeLayout(false);
        this.editorTable.PerformLayout();
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.DataGridView recordsGrid;
    private System.Windows.Forms.Label totalLabel;
    private System.Windows.Forms.FlowLayoutPanel filterPanel;
    private System.Windows.Forms.Label searchLabel;
    private System.Windows.Forms.TextBox searchTextBox;
    private System.Windows.Forms.ComboBox materialFilterComboBox;
    private System.Windows.Forms.Label fromLabel;
    private System.Windows.Forms.DateTimePicker fromPicker;
    private System.Windows.Forms.Label toLabel;
    private System.Windows.Forms.DateTimePicker toPicker;
    private System.Windows.Forms.Panel editorPanel;
    private System.Windows.Forms.TableLayoutPanel editorTable;
    private System.Windows.Forms.Label modeLabel;
    private System.Windows.Forms.Label taskLabel;
    private System.Windows.Forms.ComboBox taskComboBox;
    private System.Windows.Forms.Label materialLabel;
    private System.Windows.Forms.ComboBox materialComboBox;
    private System.Windows.Forms.Label collectedOnLabel;
    private System.Windows.Forms.DateTimePicker collectedOnPicker;
    private System.Windows.Forms.Label quantityLabel;
    private System.Windows.Forms.NumericUpDown quantityInput;
    private System.Windows.Forms.Label notesLabel;
    private System.Windows.Forms.TextBox notesTextBox;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button newButton;
    private System.Windows.Forms.Button deleteButton;
    private System.Windows.Forms.Panel headerPanel;
    private System.Windows.Forms.Label titleLabel;
}
