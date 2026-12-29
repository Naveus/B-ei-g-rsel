namespace RecyclingTracker.App.Forms;

partial class MainMenuForm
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
        this.menuPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.usersButton = new System.Windows.Forms.Button();
        this.businessesButton = new System.Windows.Forms.Button();
        this.materialsButton = new System.Windows.Forms.Button();
        this.planningButton = new System.Windows.Forms.Button();
        this.recordsButton = new System.Windows.Forms.Button();
        this.reportsButton = new System.Windows.Forms.Button();
        this.settingsButton = new System.Windows.Forms.Button();
        this.summaryPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.openTasksPanel = new System.Windows.Forms.Panel();
        this.openTasksValueLabel = new System.Windows.Forms.Label();
        this.openTasksCaptionLabel = new System.Windows.Forms.Label();
        this.completedTasksPanel = new System.Windows.Forms.Panel();
        this.completedTasksValueLabel = new System.Windows.Forms.Label();
        this.completedTasksCaptionLabel = new System.Windows.Forms.Label();
        this.collectedPanel = new System.Windows.Forms.Panel();
        this.collectedValueLabel = new System.Windows.Forms.Label();
        this.collectedCaptionLabel = new System.Windows.Forms.Label();
        this.headerPanel = new System.Windows.Forms.Panel();
        this.titleLabel = new System.Windows.Forms.Label();
        this.userLabel = new System.Windows.Forms.Label();
        this.signOutButton = new System.Windows.Forms.Button();
        this.menuPanel.SuspendLayout();
        this.summaryPanel.SuspendLayout();
        this.openTasksPanel.SuspendLayout();
        this.completedTasksPanel.SuspendLayout();
        this.collectedPanel.SuspendLayout();
        this.headerPanel.SuspendLayout();
        this.SuspendLayout();
        // 
        // menuPanel
        // 
        this.menuPanel.Controls.Add(this.usersButton);
        this.menuPanel.Controls.Add(this.businessesButton);
        this.menuPanel.Controls.Add(this.materialsButton);
        this.menuPanel.Controls.Add(this.planningButton);
        this.menuPanel.Controls.Add(this.recordsButton);
        this.menuPanel.Controls.Add(this.reportsButton);
        this.menuPanel.Controls.Add(this.settingsButton);
        this.menuPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.menuPanel.AutoScroll = true;
        this.menuPanel.Padding = new System.Windows.Forms.Padding(18, 6, 18, 18);
        this.menuPanel.TabIndex = 1;
        this.menuPanel.Name = "menuPanel";
        // 
        // usersButton
        // 
        this.usersButton.Size = new System.Drawing.Size(222, 110);
        this.usersButton.Margin = new System.Windows.Forms.Padding(8);
        this.usersButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.usersButton.Text = global::RecyclingTracker.Core.Localization.UiText.Users;
        this.usersButton.TabIndex = 0;
        this.usersButton.Name = "usersButton";
        this.usersButton.Click += new System.EventHandler(this.UsersButton_Click);
        // 
        // businessesButton
        // 
        this.businessesButton.Size = new System.Drawing.Size(222, 110);
        this.businessesButton.Margin = new System.Windows.Forms.Padding(8);
        this.businessesButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.businessesButton.Text = global::RecyclingTracker.Core.Localization.UiText.Businesses;
        this.businessesButton.TabIndex = 1;
        this.businessesButton.Name = "businessesButton";
        this.businessesButton.Click += new System.EventHandler(this.BusinessesButton_Click);
        // 
        // materialsButton
        // 
        this.materialsButton.Size = new System.Drawing.Size(222, 110);
        this.materialsButton.Margin = new System.Windows.Forms.Padding(8);
        this.materialsButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.materialsButton.Text = global::RecyclingTracker.Core.Localization.UiText.Materials;
        this.materialsButton.TabIndex = 2;
        this.materialsButton.Name = "materialsButton";
        this.materialsButton.Click += new System.EventHandler(this.MaterialsButton_Click);
        // 
        // planningButton
        // 
        this.planningButton.Size = new System.Drawing.Size(222, 110);
        this.planningButton.Margin = new System.Windows.Forms.Padding(8);
        this.planningButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.planningButton.Text = global::RecyclingTracker.Core.Localization.UiText.Planning;
        this.planningButton.TabIndex = 3;
        this.planningButton.Name = "planningButton";
        this.planningButton.Click += new System.EventHandler(this.PlanningButton_Click);
        // 
        // recordsButton
        // 
        this.recordsButton.Size = new System.Drawing.Size(222, 110);
        this.recordsButton.Margin = new System.Windows.Forms.Padding(8);
        this.recordsButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.recordsButton.Text = global::RecyclingTracker.Core.Localization.UiText.Records;
        this.recordsButton.TabIndex = 4;
        this.recordsButton.Name = "recordsButton";
        this.recordsButton.Click += new System.EventHandler(this.RecordsButton_Click);
        // 
        // reportsButton
        // 
        this.reportsButton.Size = new System.Drawing.Size(222, 110);
        this.reportsButton.Margin = new System.Windows.Forms.Padding(8);
        this.reportsButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.reportsButton.Text = global::RecyclingTracker.Core.Localization.UiText.Reports;
        this.reportsButton.TabIndex = 5;
        this.reportsButton.Name = "reportsButton";
        this.reportsButton.Click += new System.EventHandler(this.ReportsButton_Click);
        // 
        // settingsButton
        // 
        this.settingsButton.Size = new System.Drawing.Size(222, 110);
        this.settingsButton.Margin = new System.Windows.Forms.Padding(8);
        this.settingsButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.settingsButton.Text = global::RecyclingTracker.Core.Localization.UiText.Settings;
        this.settingsButton.TabIndex = 6;
        this.settingsButton.Name = "settingsButton";
        this.settingsButton.Click += new System.EventHandler(this.SettingsButton_Click);
        // 
        // summaryPanel
        // 
        this.summaryPanel.Controls.Add(this.openTasksPanel);
        this.summaryPanel.Controls.Add(this.completedTasksPanel);
        this.summaryPanel.Controls.Add(this.collectedPanel);
        this.summaryPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.summaryPanel.AutoSize = true;
        this.summaryPanel.Padding = new System.Windows.Forms.Padding(18, 16, 18, 4);
        this.summaryPanel.Name = "summaryPanel";
        // 
        // openTasksPanel
        // 
        this.openTasksPanel.Controls.Add(this.openTasksValueLabel);
        this.openTasksPanel.Controls.Add(this.openTasksCaptionLabel);
        this.openTasksPanel.Size = new System.Drawing.Size(300, 92);
        this.openTasksPanel.Margin = new System.Windows.Forms.Padding(8);
        this.openTasksPanel.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        this.openTasksPanel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Card;
        this.openTasksPanel.Name = "openTasksPanel";
        // 
        // openTasksValueLabel
        // 
        this.openTasksValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.openTasksValueLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.openTasksValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.openTasksValueLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Accent;
        this.openTasksValueLabel.Name = "openTasksValueLabel";
        // 
        // openTasksCaptionLabel
        // 
        this.openTasksCaptionLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.openTasksCaptionLabel.Size = new System.Drawing.Size(100, 24);
        this.openTasksCaptionLabel.Text = global::RecyclingTracker.Core.Localization.UiText.OpenTasks;
        this.openTasksCaptionLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Muted;
        this.openTasksCaptionLabel.Name = "openTasksCaptionLabel";
        // 
        // completedTasksPanel
        // 
        this.completedTasksPanel.Controls.Add(this.completedTasksValueLabel);
        this.completedTasksPanel.Controls.Add(this.completedTasksCaptionLabel);
        this.completedTasksPanel.Size = new System.Drawing.Size(300, 92);
        this.completedTasksPanel.Margin = new System.Windows.Forms.Padding(8);
        this.completedTasksPanel.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        this.completedTasksPanel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Card;
        this.completedTasksPanel.Name = "completedTasksPanel";
        // 
        // completedTasksValueLabel
        // 
        this.completedTasksValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.completedTasksValueLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.completedTasksValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.completedTasksValueLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Accent;
        this.completedTasksValueLabel.Name = "completedTasksValueLabel";
        // 
        // completedTasksCaptionLabel
        // 
        this.completedTasksCaptionLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.completedTasksCaptionLabel.Size = new System.Drawing.Size(100, 24);
        this.completedTasksCaptionLabel.Text = global::RecyclingTracker.Core.Localization.UiText.CompletedTasks;
        this.completedTasksCaptionLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Muted;
        this.completedTasksCaptionLabel.Name = "completedTasksCaptionLabel";
        // 
        // collectedPanel
        // 
        this.collectedPanel.Controls.Add(this.collectedValueLabel);
        this.collectedPanel.Controls.Add(this.collectedCaptionLabel);
        this.collectedPanel.Size = new System.Drawing.Size(300, 92);
        this.collectedPanel.Margin = new System.Windows.Forms.Padding(8);
        this.collectedPanel.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        this.collectedPanel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Card;
        this.collectedPanel.Name = "collectedPanel";
        // 
        // collectedValueLabel
        // 
        this.collectedValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.collectedValueLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.collectedValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.collectedValueLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Accent;
        this.collectedValueLabel.Name = "collectedValueLabel";
        // 
        // collectedCaptionLabel
        // 
        this.collectedCaptionLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.collectedCaptionLabel.Size = new System.Drawing.Size(100, 24);
        this.collectedCaptionLabel.Text = global::RecyclingTracker.Core.Localization.UiText.CollectedThisMonth;
        this.collectedCaptionLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Muted;
        this.collectedCaptionLabel.Name = "collectedCaptionLabel";
        // 
        // headerPanel
        // 
        this.headerPanel.Controls.Add(this.titleLabel);
        this.headerPanel.Controls.Add(this.userLabel);
        this.headerPanel.Controls.Add(this.signOutButton);
        this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.headerPanel.Size = new System.Drawing.Size(100, 76);
        this.headerPanel.Padding = new System.Windows.Forms.Padding(26, 18, 26, 18);
        this.headerPanel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Header;
        this.headerPanel.Name = "headerPanel";
        // 
        // titleLabel
        // 
        this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.titleLabel.AutoEllipsis = true;
        this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this.titleLabel.Text = global::RecyclingTracker.Core.Localization.UiText.AppName;
        this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.titleLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Header;
        this.titleLabel.Name = "titleLabel";
        // 
        // userLabel
        // 
        this.userLabel.Dock = System.Windows.Forms.DockStyle.Right;
        this.userLabel.Size = new System.Drawing.Size(270, 40);
        this.userLabel.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
        this.userLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.userLabel.AutoEllipsis = true;
        this.userLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Header;
        this.userLabel.Name = "userLabel";
        // 
        // signOutButton
        // 
        this.signOutButton.Dock = System.Windows.Forms.DockStyle.Right;
        this.signOutButton.Size = new System.Drawing.Size(140, 40);
        this.signOutButton.Text = global::RecyclingTracker.Core.Localization.UiText.SignOut;
        this.signOutButton.Name = "signOutButton";
        this.signOutButton.Click += new System.EventHandler(this.SignOutButton_Click);
        // 
        // MainMenuForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(1000, 600);
        this.Text = global::RecyclingTracker.Core.Localization.UiText.AppName;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.MinimumSize = new System.Drawing.Size(820, 560);
        this.Controls.Add(this.menuPanel);
        this.Controls.Add(this.summaryPanel);
        this.Controls.Add(this.headerPanel);
        this.Name = "MainMenuForm";
        this.menuPanel.ResumeLayout(false);
        this.menuPanel.PerformLayout();
        this.summaryPanel.ResumeLayout(false);
        this.summaryPanel.PerformLayout();
        this.openTasksPanel.ResumeLayout(false);
        this.openTasksPanel.PerformLayout();
        this.completedTasksPanel.ResumeLayout(false);
        this.completedTasksPanel.PerformLayout();
        this.collectedPanel.ResumeLayout(false);
        this.collectedPanel.PerformLayout();
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.FlowLayoutPanel menuPanel;
    private System.Windows.Forms.Button usersButton;
    private System.Windows.Forms.Button businessesButton;
    private System.Windows.Forms.Button materialsButton;
    private System.Windows.Forms.Button planningButton;
    private System.Windows.Forms.Button recordsButton;
    private System.Windows.Forms.Button reportsButton;
    private System.Windows.Forms.Button settingsButton;
    private System.Windows.Forms.FlowLayoutPanel summaryPanel;
    private System.Windows.Forms.Panel openTasksPanel;
    private System.Windows.Forms.Label openTasksValueLabel;
    private System.Windows.Forms.Label openTasksCaptionLabel;
    private System.Windows.Forms.Panel completedTasksPanel;
    private System.Windows.Forms.Label completedTasksValueLabel;
    private System.Windows.Forms.Label completedTasksCaptionLabel;
    private System.Windows.Forms.Panel collectedPanel;
    private System.Windows.Forms.Label collectedValueLabel;
    private System.Windows.Forms.Label collectedCaptionLabel;
    private System.Windows.Forms.Panel headerPanel;
    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.Label userLabel;
    private System.Windows.Forms.Button signOutButton;
}
