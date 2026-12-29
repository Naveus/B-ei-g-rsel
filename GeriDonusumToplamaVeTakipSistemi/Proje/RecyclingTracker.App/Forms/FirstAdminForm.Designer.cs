namespace RecyclingTracker.App.Forms;

partial class FirstAdminForm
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
        this.fieldsTable = new System.Windows.Forms.TableLayoutPanel();
        this.hintLabel = new System.Windows.Forms.Label();
        this.fullNameLabel = new System.Windows.Forms.Label();
        this.fullNameTextBox = new System.Windows.Forms.TextBox();
        this.usernameLabel = new System.Windows.Forms.Label();
        this.usernameTextBox = new System.Windows.Forms.TextBox();
        this.passwordLabel = new System.Windows.Forms.Label();
        this.passwordTextBox = new System.Windows.Forms.TextBox();
        this.passwordRepeatLabel = new System.Windows.Forms.Label();
        this.passwordRepeatTextBox = new System.Windows.Forms.TextBox();
        this.createButton = new System.Windows.Forms.Button();
        this.headerPanel = new System.Windows.Forms.Panel();
        this.titleLabel = new System.Windows.Forms.Label();
        this.fieldsTable.SuspendLayout();
        this.headerPanel.SuspendLayout();
        this.SuspendLayout();
        // 
        // fieldsTable
        // 
        this.fieldsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.fieldsTable.Controls.Add(this.hintLabel, 0, 0);
        this.fieldsTable.Controls.Add(this.fullNameLabel, 0, 1);
        this.fieldsTable.Controls.Add(this.fullNameTextBox, 0, 2);
        this.fieldsTable.Controls.Add(this.usernameLabel, 0, 3);
        this.fieldsTable.Controls.Add(this.usernameTextBox, 0, 4);
        this.fieldsTable.Controls.Add(this.passwordLabel, 0, 5);
        this.fieldsTable.Controls.Add(this.passwordTextBox, 0, 6);
        this.fieldsTable.Controls.Add(this.passwordRepeatLabel, 0, 7);
        this.fieldsTable.Controls.Add(this.passwordRepeatTextBox, 0, 8);
        this.fieldsTable.Controls.Add(this.createButton, 0, 9);
        this.fieldsTable.Dock = System.Windows.Forms.DockStyle.Fill;
        this.fieldsTable.AutoSize = false;
        this.fieldsTable.ColumnCount = 1;
        this.fieldsTable.Padding = new System.Windows.Forms.Padding(30, 12, 30, 16);
        this.fieldsTable.Name = "fieldsTable";
        // 
        // hintLabel
        // 
        this.hintLabel.TabIndex = 0;
        this.hintLabel.AutoSize = true;
        this.hintLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.hintLabel.Text = global::RecyclingTracker.Core.Localization.UiText.FirstAdminHint;
        this.hintLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Muted;
        this.hintLabel.MaximumSize = new System.Drawing.Size(350, 0);
        this.hintLabel.Name = "hintLabel";
        // 
        // fullNameLabel
        // 
        this.fullNameLabel.TabIndex = 1;
        this.fullNameLabel.AutoSize = true;
        this.fullNameLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.fullNameLabel.Text = global::RecyclingTracker.Core.Localization.UiText.FullName;
        this.fullNameLabel.Name = "fullNameLabel";
        // 
        // fullNameTextBox
        // 
        this.fullNameTextBox.TabIndex = 2;
        this.fullNameTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.fullNameTextBox.Name = "fullNameTextBox";
        // 
        // usernameLabel
        // 
        this.usernameLabel.TabIndex = 3;
        this.usernameLabel.AutoSize = true;
        this.usernameLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.usernameLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Username;
        this.usernameLabel.Name = "usernameLabel";
        // 
        // usernameTextBox
        // 
        this.usernameTextBox.TabIndex = 4;
        this.usernameTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.usernameTextBox.Name = "usernameTextBox";
        // 
        // passwordLabel
        // 
        this.passwordLabel.TabIndex = 5;
        this.passwordLabel.AutoSize = true;
        this.passwordLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.passwordLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Password;
        this.passwordLabel.Name = "passwordLabel";
        // 
        // passwordTextBox
        // 
        this.passwordTextBox.TabIndex = 6;
        this.passwordTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.passwordTextBox.UseSystemPasswordChar = true;
        this.passwordTextBox.Name = "passwordTextBox";
        // 
        // passwordRepeatLabel
        // 
        this.passwordRepeatLabel.TabIndex = 7;
        this.passwordRepeatLabel.AutoSize = true;
        this.passwordRepeatLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.passwordRepeatLabel.Text = global::RecyclingTracker.Core.Localization.UiText.PasswordRepeat;
        this.passwordRepeatLabel.Name = "passwordRepeatLabel";
        // 
        // passwordRepeatTextBox
        // 
        this.passwordRepeatTextBox.TabIndex = 8;
        this.passwordRepeatTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.passwordRepeatTextBox.UseSystemPasswordChar = true;
        this.passwordRepeatTextBox.Name = "passwordRepeatTextBox";
        // 
        // createButton
        // 
        this.createButton.TabIndex = 9;
        this.createButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.createButton.Size = new System.Drawing.Size(280, 38);
        this.createButton.Margin = new System.Windows.Forms.Padding(3, 18, 3, 0);
        this.createButton.Text = global::RecyclingTracker.Core.Localization.UiText.CreateAccount;
        this.createButton.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Primary;
        this.createButton.Name = "createButton";
        this.createButton.Click += new System.EventHandler(this.CreateButton_Click);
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
        this.titleLabel.Text = global::RecyclingTracker.Core.Localization.UiText.FirstAdmin;
        this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.titleLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Header;
        this.titleLabel.Name = "titleLabel";
        // 
        // FirstAdminForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(420, 500);
        this.Text = global::RecyclingTracker.Core.Localization.UiText.FirstAdmin;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.AcceptButton = this.createButton;
        this.Controls.Add(this.fieldsTable);
        this.Controls.Add(this.headerPanel);
        this.Name = "FirstAdminForm";
        this.fieldsTable.ResumeLayout(false);
        this.fieldsTable.PerformLayout();
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel fieldsTable;
    private System.Windows.Forms.Label hintLabel;
    private System.Windows.Forms.Label fullNameLabel;
    private System.Windows.Forms.TextBox fullNameTextBox;
    private System.Windows.Forms.Label usernameLabel;
    private System.Windows.Forms.TextBox usernameTextBox;
    private System.Windows.Forms.Label passwordLabel;
    private System.Windows.Forms.TextBox passwordTextBox;
    private System.Windows.Forms.Label passwordRepeatLabel;
    private System.Windows.Forms.TextBox passwordRepeatTextBox;
    private System.Windows.Forms.Button createButton;
    private System.Windows.Forms.Panel headerPanel;
    private System.Windows.Forms.Label titleLabel;
}
