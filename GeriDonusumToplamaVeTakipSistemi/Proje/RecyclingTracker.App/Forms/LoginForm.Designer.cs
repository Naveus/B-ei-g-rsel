namespace RecyclingTracker.App.Forms;

partial class LoginForm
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
        this.usernameLabel = new System.Windows.Forms.Label();
        this.usernameTextBox = new System.Windows.Forms.TextBox();
        this.passwordLabel = new System.Windows.Forms.Label();
        this.passwordTextBox = new System.Windows.Forms.TextBox();
        this.loginButton = new System.Windows.Forms.Button();
        this.headerPanel = new System.Windows.Forms.Panel();
        this.titleLabel = new System.Windows.Forms.Label();
        this.fieldsTable.SuspendLayout();
        this.headerPanel.SuspendLayout();
        this.SuspendLayout();
        // 
        // fieldsTable
        // 
        this.fieldsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.fieldsTable.Controls.Add(this.usernameLabel, 0, 0);
        this.fieldsTable.Controls.Add(this.usernameTextBox, 0, 1);
        this.fieldsTable.Controls.Add(this.passwordLabel, 0, 2);
        this.fieldsTable.Controls.Add(this.passwordTextBox, 0, 3);
        this.fieldsTable.Controls.Add(this.loginButton, 0, 4);
        this.fieldsTable.Dock = System.Windows.Forms.DockStyle.Fill;
        this.fieldsTable.AutoSize = false;
        this.fieldsTable.ColumnCount = 1;
        this.fieldsTable.Padding = new System.Windows.Forms.Padding(30, 16, 30, 16);
        this.fieldsTable.Name = "fieldsTable";
        // 
        // usernameLabel
        // 
        this.usernameLabel.TabIndex = 0;
        this.usernameLabel.AutoSize = true;
        this.usernameLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.usernameLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Username;
        this.usernameLabel.Name = "usernameLabel";
        // 
        // usernameTextBox
        // 
        this.usernameTextBox.TabIndex = 1;
        this.usernameTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.usernameTextBox.Name = "usernameTextBox";
        // 
        // passwordLabel
        // 
        this.passwordLabel.TabIndex = 2;
        this.passwordLabel.AutoSize = true;
        this.passwordLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
        this.passwordLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Password;
        this.passwordLabel.Name = "passwordLabel";
        // 
        // passwordTextBox
        // 
        this.passwordTextBox.TabIndex = 3;
        this.passwordTextBox.Dock = System.Windows.Forms.DockStyle.Top;
        this.passwordTextBox.UseSystemPasswordChar = true;
        this.passwordTextBox.Name = "passwordTextBox";
        // 
        // loginButton
        // 
        this.loginButton.TabIndex = 4;
        this.loginButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.loginButton.Size = new System.Drawing.Size(280, 38);
        this.loginButton.Margin = new System.Windows.Forms.Padding(3, 18, 3, 0);
        this.loginButton.Text = global::RecyclingTracker.Core.Localization.UiText.Login;
        this.loginButton.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Primary;
        this.loginButton.Name = "loginButton";
        this.loginButton.Click += new System.EventHandler(this.LoginButton_Click);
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
        this.titleLabel.Text = global::RecyclingTracker.Core.Localization.UiText.Login;
        this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.titleLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Header;
        this.titleLabel.Name = "titleLabel";
        // 
        // LoginForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(420, 320);
        this.Text = global::RecyclingTracker.Core.Localization.UiText.Login;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.AcceptButton = this.loginButton;
        this.Controls.Add(this.fieldsTable);
        this.Controls.Add(this.headerPanel);
        this.Name = "LoginForm";
        this.fieldsTable.ResumeLayout(false);
        this.fieldsTable.PerformLayout();
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel fieldsTable;
    private System.Windows.Forms.Label usernameLabel;
    private System.Windows.Forms.TextBox usernameTextBox;
    private System.Windows.Forms.Label passwordLabel;
    private System.Windows.Forms.TextBox passwordTextBox;
    private System.Windows.Forms.Button loginButton;
    private System.Windows.Forms.Panel headerPanel;
    private System.Windows.Forms.Label titleLabel;
}
