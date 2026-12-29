namespace RecyclingTracker.App.Forms;

partial class SettingsForm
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
        this.passwordTable = new System.Windows.Forms.TableLayoutPanel();
        this.passwordHeadingLabel = new System.Windows.Forms.Label();
        this.currentPasswordLabel = new System.Windows.Forms.Label();
        this.currentPasswordTextBox = new System.Windows.Forms.TextBox();
        this.newPasswordLabel = new System.Windows.Forms.Label();
        this.newPasswordTextBox = new System.Windows.Forms.TextBox();
        this.newPasswordRepeatLabel = new System.Windows.Forms.Label();
        this.newPasswordRepeatTextBox = new System.Windows.Forms.TextBox();
        this.changePasswordButton = new System.Windows.Forms.Button();
        this.appearanceTable = new System.Windows.Forms.TableLayoutPanel();
        this.appearanceHeadingLabel = new System.Windows.Forms.Label();
        this.themeLabel = new System.Windows.Forms.Label();
        this.themeComboBox = new System.Windows.Forms.ComboBox();
        this.accentLabel = new System.Windows.Forms.Label();
        this.accentComboBox = new System.Windows.Forms.ComboBox();
        this.saveAppearanceButton = new System.Windows.Forms.Button();
        this.headerPanel = new System.Windows.Forms.Panel();
        this.titleLabel = new System.Windows.Forms.Label();
        this.passwordTable.SuspendLayout();
        this.appearanceTable.SuspendLayout();
        this.headerPanel.SuspendLayout();
        this.SuspendLayout();
        // 
        // passwordTable
        // 
        this.passwordTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.passwordTable.Controls.Add(this.passwordHeadingLabel, 0, 0);
        this.passwordTable.Controls.Add(this.currentPasswordLabel, 0, 1);
        this.passwordTable.Controls.Add(this.currentPasswordTextBox, 0, 2);
        this.passwordTable.Controls.Add(this.newPasswordLabel, 0, 3);
        this.passwordTable.Controls.Add(this.newPasswordTextBox, 0, 4);
        this.passwordTable.Controls.Add(this.newPasswordRepeatLabel, 0, 5);
        this.passwordTable.Controls.Add(this.newPasswordRepeatTextBox, 0, 6);
        this.passwordTable.Controls.Add(this.changePasswordButton, 0, 7);
        this.passwordTable.Dock = System.Windows.Forms.DockStyle.Fill;
        this.passwordTable.AutoSize = false;
        this.passwordTable.ColumnCount = 1;
        this.passwordTable.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
        this.passwordTable.TabIndex = 1;
        this.passwordTable.Name = "passwordTable";
        // 
        // passwordHeadingLabel
        // 
        this.passwordHeadingLabel.TabIndex = 0;
        this.passwordHeadingLabel.AutoSize = true;
        this.passwordHeadingLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.passwordHeadingLabel.Text = global::RecyclingTracker.Core.Localization.UiText.ChangePassword;
        this.passwordHeadingLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.passwordHeadingLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Accent;
        this.passwordHeadingLabel.Name = "passwordHeadingLabel";
        // 
        // currentPasswordLabel
        // 
        this.currentPasswordLabel.TabIndex = 1;
        this.currentPasswordLabel.AutoSize = true;
        this.currentPasswordLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.currentPasswordLabel.Text = global::RecyclingTracker.Core.Localization.UiText.CurrentPassword;
        this.currentPasswordLabel.Name = "currentPasswordLabel";
        // 
        // currentPasswordTextBox
        // 
        this.currentPasswordTextBox.TabIndex = 2;
        this.currentPasswordTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.currentPasswordTextBox.UseSystemPasswordChar = true;
        this.currentPasswordTextBox.Name = "currentPasswordTextBox";
        // 
        // newPasswordLabel
        // 
        this.newPasswordLabel.TabIndex = 3;
        this.newPasswordLabel.AutoSize = true;
        this.newPasswordLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.newPasswordLabel.Text = global::RecyclingTracker.Core.Localization.UiText.NewPassword;
        this.newPasswordLabel.Name = "newPasswordLabel";
        // 
        // newPasswordTextBox
        // 
        this.newPasswordTextBox.TabIndex = 4;
        this.newPasswordTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.newPasswordTextBox.UseSystemPasswordChar = true;
        this.newPasswordTextBox.Name = "newPasswordTextBox";
        // 
        // newPasswordRepeatLabel
        // 
        this.newPasswordRepeatLabel.TabIndex = 5;
        this.newPasswordRepeatLabel.AutoSize = true;
        this.newPasswordRepeatLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.newPasswordRepeatLabel.Text = global::RecyclingTracker.Core.Localization.UiText.NewPasswordRepeat;
        this.newPasswordRepeatLabel.Name = "newPasswordRepeatLabel";
        // 
        // newPasswordRepeatTextBox
        // 
        this.newPasswordRepeatTextBox.TabIndex = 6;
        this.newPasswordRepeatTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.newPasswordRepeatTextBox.UseSystemPasswordChar = true;
        this.newPasswordRepeatTextBox.Name = "newPasswordRepeatTextBox";
        // 
        // changePasswordButton
        // 
        this.changePasswordButton.TabIndex = 7;
        this.changePasswordButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.changePasswordButton.Size = new System.Drawing.Size(280, 38);
        this.changePasswordButton.Margin = new System.Windows.Forms.Padding(3, 16, 3, 0);
        this.changePasswordButton.Text = global::RecyclingTracker.Core.Localization.UiText.ChangePassword;
        this.changePasswordButton.Name = "changePasswordButton";
        this.changePasswordButton.Click += new System.EventHandler(this.ChangePasswordButton_Click);
        // 
        // appearanceTable
        // 
        this.appearanceTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.appearanceTable.Controls.Add(this.appearanceHeadingLabel, 0, 0);
        this.appearanceTable.Controls.Add(this.themeLabel, 0, 1);
        this.appearanceTable.Controls.Add(this.themeComboBox, 0, 2);
        this.appearanceTable.Controls.Add(this.accentLabel, 0, 3);
        this.appearanceTable.Controls.Add(this.accentComboBox, 0, 4);
        this.appearanceTable.Controls.Add(this.saveAppearanceButton, 0, 5);
        this.appearanceTable.Dock = System.Windows.Forms.DockStyle.Left;
        this.appearanceTable.AutoSize = false;
        this.appearanceTable.ColumnCount = 1;
        this.appearanceTable.Size = new System.Drawing.Size(370, 100);
        this.appearanceTable.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
        this.appearanceTable.TabIndex = 0;
        this.appearanceTable.Name = "appearanceTable";
        // 
        // appearanceHeadingLabel
        // 
        this.appearanceHeadingLabel.TabIndex = 0;
        this.appearanceHeadingLabel.AutoSize = true;
        this.appearanceHeadingLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.appearanceHeadingLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Appearance;
        this.appearanceHeadingLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.appearanceHeadingLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Accent;
        this.appearanceHeadingLabel.Name = "appearanceHeadingLabel";
        // 
        // themeLabel
        // 
        this.themeLabel.TabIndex = 1;
        this.themeLabel.AutoSize = true;
        this.themeLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.themeLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Theme;
        this.themeLabel.Name = "themeLabel";
        // 
        // themeComboBox
        // 
        this.themeComboBox.TabIndex = 2;
        this.themeComboBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.themeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.themeComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.themeComboBox.Name = "themeComboBox";
        // 
        // accentLabel
        // 
        this.accentLabel.TabIndex = 3;
        this.accentLabel.AutoSize = true;
        this.accentLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.accentLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Accent;
        this.accentLabel.Name = "accentLabel";
        // 
        // accentComboBox
        // 
        this.accentComboBox.TabIndex = 4;
        this.accentComboBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.accentComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.accentComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.accentComboBox.Name = "accentComboBox";
        // 
        // saveAppearanceButton
        // 
        this.saveAppearanceButton.TabIndex = 5;
        this.saveAppearanceButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.saveAppearanceButton.Size = new System.Drawing.Size(280, 38);
        this.saveAppearanceButton.Margin = new System.Windows.Forms.Padding(3, 16, 3, 0);
        this.saveAppearanceButton.Text = global::RecyclingTracker.Core.Localization.UiText.SaveAppearance;
        this.saveAppearanceButton.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Primary;
        this.saveAppearanceButton.Name = "saveAppearanceButton";
        this.saveAppearanceButton.Click += new System.EventHandler(this.SaveAppearanceButton_Click);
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
        this.titleLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Settings;
        this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.titleLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Header;
        this.titleLabel.Name = "titleLabel";
        // 
        // SettingsForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(760, 420);
        this.Text = global::RecyclingTracker.Core.Localization.UiText.Settings;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.ShowInTaskbar = false;
        this.Controls.Add(this.passwordTable);
        this.Controls.Add(this.appearanceTable);
        this.Controls.Add(this.headerPanel);
        this.Name = "SettingsForm";
        this.passwordTable.ResumeLayout(false);
        this.passwordTable.PerformLayout();
        this.appearanceTable.ResumeLayout(false);
        this.appearanceTable.PerformLayout();
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel passwordTable;
    private System.Windows.Forms.Label passwordHeadingLabel;
    private System.Windows.Forms.Label currentPasswordLabel;
    private System.Windows.Forms.TextBox currentPasswordTextBox;
    private System.Windows.Forms.Label newPasswordLabel;
    private System.Windows.Forms.TextBox newPasswordTextBox;
    private System.Windows.Forms.Label newPasswordRepeatLabel;
    private System.Windows.Forms.TextBox newPasswordRepeatTextBox;
    private System.Windows.Forms.Button changePasswordButton;
    private System.Windows.Forms.TableLayoutPanel appearanceTable;
    private System.Windows.Forms.Label appearanceHeadingLabel;
    private System.Windows.Forms.Label themeLabel;
    private System.Windows.Forms.ComboBox themeComboBox;
    private System.Windows.Forms.Label accentLabel;
    private System.Windows.Forms.ComboBox accentComboBox;
    private System.Windows.Forms.Button saveAppearanceButton;
    private System.Windows.Forms.Panel headerPanel;
    private System.Windows.Forms.Label titleLabel;
}
