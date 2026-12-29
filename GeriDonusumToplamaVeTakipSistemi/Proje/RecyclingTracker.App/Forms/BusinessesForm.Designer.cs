namespace RecyclingTracker.App.Forms;

partial class BusinessesForm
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
        this.filterPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.searchLabel = new System.Windows.Forms.Label();
        this.searchTextBox = new System.Windows.Forms.TextBox();
        this.editorPanel = new System.Windows.Forms.Panel();
        this.editorTable = new System.Windows.Forms.TableLayoutPanel();
        this.modeLabel = new System.Windows.Forms.Label();
        this.nameLabel = new System.Windows.Forms.Label();
        this.nameTextBox = new System.Windows.Forms.TextBox();
        this.contactLabel = new System.Windows.Forms.Label();
        this.contactTextBox = new System.Windows.Forms.TextBox();
        this.phoneLabel = new System.Windows.Forms.Label();
        this.phoneTextBox = new System.Windows.Forms.TextBox();
        this.addressLabel = new System.Windows.Forms.Label();
        this.addressTextBox = new System.Windows.Forms.TextBox();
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
        // filterPanel
        // 
        this.filterPanel.Controls.Add(this.searchLabel);
        this.filterPanel.Controls.Add(this.searchTextBox);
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
        this.editorTable.Controls.Add(this.nameLabel, 0, 1);
        this.editorTable.Controls.Add(this.nameTextBox, 0, 2);
        this.editorTable.Controls.Add(this.contactLabel, 0, 3);
        this.editorTable.Controls.Add(this.contactTextBox, 0, 4);
        this.editorTable.Controls.Add(this.phoneLabel, 0, 5);
        this.editorTable.Controls.Add(this.phoneTextBox, 0, 6);
        this.editorTable.Controls.Add(this.addressLabel, 0, 7);
        this.editorTable.Controls.Add(this.addressTextBox, 0, 8);
        this.editorTable.Controls.Add(this.saveButton, 0, 9);
        this.editorTable.Controls.Add(this.newButton, 0, 10);
        this.editorTable.Controls.Add(this.deleteButton, 0, 11);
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
        // nameLabel
        // 
        this.nameLabel.TabIndex = 1;
        this.nameLabel.AutoSize = true;
        this.nameLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.nameLabel.Text = global::RecyclingTracker.Core.Localization.UiText.BusinessName;
        this.nameLabel.Name = "nameLabel";
        // 
        // nameTextBox
        // 
        this.nameTextBox.TabIndex = 2;
        this.nameTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.nameTextBox.Name = "nameTextBox";
        // 
        // contactLabel
        // 
        this.contactLabel.TabIndex = 3;
        this.contactLabel.AutoSize = true;
        this.contactLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.contactLabel.Text = global::RecyclingTracker.Core.Localization.UiText.ContactName;
        this.contactLabel.Name = "contactLabel";
        // 
        // contactTextBox
        // 
        this.contactTextBox.TabIndex = 4;
        this.contactTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.contactTextBox.Name = "contactTextBox";
        // 
        // phoneLabel
        // 
        this.phoneLabel.TabIndex = 5;
        this.phoneLabel.AutoSize = true;
        this.phoneLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.phoneLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Phone;
        this.phoneLabel.Name = "phoneLabel";
        // 
        // phoneTextBox
        // 
        this.phoneTextBox.TabIndex = 6;
        this.phoneTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.phoneTextBox.Name = "phoneTextBox";
        // 
        // addressLabel
        // 
        this.addressLabel.TabIndex = 7;
        this.addressLabel.AutoSize = true;
        this.addressLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.addressLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Address;
        this.addressLabel.Name = "addressLabel";
        // 
        // addressTextBox
        // 
        this.addressTextBox.TabIndex = 8;
        this.addressTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.addressTextBox.Multiline = true;
        this.addressTextBox.Size = new System.Drawing.Size(280, 76);
        this.addressTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.addressTextBox.Name = "addressTextBox";
        // 
        // saveButton
        // 
        this.saveButton.TabIndex = 9;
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
        this.newButton.TabIndex = 10;
        this.newButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.newButton.Size = new System.Drawing.Size(280, 38);
        this.newButton.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
        this.newButton.Text = global::RecyclingTracker.Core.Localization.UiText.New;
        this.newButton.Name = "newButton";
        this.newButton.Click += new System.EventHandler(this.NewButton_Click);
        // 
        // deleteButton
        // 
        this.deleteButton.TabIndex = 11;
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
        this.titleLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Businesses;
        this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.titleLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Header;
        this.titleLabel.Name = "titleLabel";
        // 
        // BusinessesForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(1100, 640);
        this.Text = global::RecyclingTracker.Core.Localization.UiText.Businesses;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.ShowInTaskbar = false;
        this.AcceptButton = this.saveButton;
        this.Controls.Add(this.recordsGrid);
        this.Controls.Add(this.filterPanel);
        this.Controls.Add(this.editorPanel);
        this.Controls.Add(this.headerPanel);
        this.Name = "BusinessesForm";
        ((System.ComponentModel.ISupportInitialize)(this.recordsGrid)).EndInit();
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
    private System.Windows.Forms.FlowLayoutPanel filterPanel;
    private System.Windows.Forms.Label searchLabel;
    private System.Windows.Forms.TextBox searchTextBox;
    private System.Windows.Forms.Panel editorPanel;
    private System.Windows.Forms.TableLayoutPanel editorTable;
    private System.Windows.Forms.Label modeLabel;
    private System.Windows.Forms.Label nameLabel;
    private System.Windows.Forms.TextBox nameTextBox;
    private System.Windows.Forms.Label contactLabel;
    private System.Windows.Forms.TextBox contactTextBox;
    private System.Windows.Forms.Label phoneLabel;
    private System.Windows.Forms.TextBox phoneTextBox;
    private System.Windows.Forms.Label addressLabel;
    private System.Windows.Forms.TextBox addressTextBox;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button newButton;
    private System.Windows.Forms.Button deleteButton;
    private System.Windows.Forms.Panel headerPanel;
    private System.Windows.Forms.Label titleLabel;
}
