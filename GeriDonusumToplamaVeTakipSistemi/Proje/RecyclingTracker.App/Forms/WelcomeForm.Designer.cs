namespace RecyclingTracker.App.Forms;

partial class WelcomeForm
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
        this.appNameLabel = new System.Windows.Forms.Label();
        this.studentLabel = new System.Windows.Forms.Label();
        this.courseLabel = new System.Windows.Forms.Label();
        this.startButton = new System.Windows.Forms.Button();
        this.hintLabel = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // 
        // appNameLabel
        // 
        this.appNameLabel.Location = new System.Drawing.Point(30, 80);
        this.appNameLabel.Size = new System.Drawing.Size(700, 60);
        this.appNameLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
        this.appNameLabel.Text = global::RecyclingTracker.Core.Localization.UiText.AppName;
        this.appNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.appNameLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Accent;
        this.appNameLabel.Name = "appNameLabel";
        this.appNameLabel.Click += new System.EventHandler(this.Start_Click);
        // 
        // studentLabel
        // 
        this.studentLabel.Location = new System.Drawing.Point(30, 165);
        this.studentLabel.Size = new System.Drawing.Size(700, 40);
        this.studentLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.studentLabel.Text = global::RecyclingTracker.Core.Localization.UiText.StudentName;
        this.studentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.studentLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Accent;
        this.studentLabel.Name = "studentLabel";
        this.studentLabel.Click += new System.EventHandler(this.Start_Click);
        // 
        // courseLabel
        // 
        this.courseLabel.Location = new System.Drawing.Point(30, 208);
        this.courseLabel.Size = new System.Drawing.Size(700, 30);
        this.courseLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
        this.courseLabel.Text = global::RecyclingTracker.Core.Localization.UiText.CourseName;
        this.courseLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.courseLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Muted;
        this.courseLabel.Name = "courseLabel";
        this.courseLabel.Click += new System.EventHandler(this.Start_Click);
        // 
        // startButton
        // 
        this.startButton.Location = new System.Drawing.Point(290, 280);
        this.startButton.Size = new System.Drawing.Size(180, 46);
        this.startButton.Text = global::RecyclingTracker.Core.Localization.UiText.Start;
        this.startButton.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Primary;
        this.startButton.Name = "startButton";
        this.startButton.Click += new System.EventHandler(this.Start_Click);
        // 
        // hintLabel
        // 
        this.hintLabel.Location = new System.Drawing.Point(30, 345);
        this.hintLabel.Size = new System.Drawing.Size(700, 30);
        this.hintLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
        this.hintLabel.Text = global::RecyclingTracker.Core.Localization.UiText.WelcomeHint;
        this.hintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.hintLabel.Tag = global::RecyclingTracker.App.Ui.ThemeTags.Muted;
        this.hintLabel.Name = "hintLabel";
        this.hintLabel.Click += new System.EventHandler(this.Start_Click);
        // 
        // WelcomeForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(760, 440);
        this.Text = global::RecyclingTracker.Core.Localization.UiText.AppName;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.AcceptButton = this.startButton;
        this.Controls.Add(this.appNameLabel);
        this.Controls.Add(this.studentLabel);
        this.Controls.Add(this.courseLabel);
        this.Controls.Add(this.startButton);
        this.Controls.Add(this.hintLabel);
        this.Name = "WelcomeForm";
        this.Click += new System.EventHandler(this.Start_Click);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label appNameLabel;
    private System.Windows.Forms.Label studentLabel;
    private System.Windows.Forms.Label courseLabel;
    private System.Windows.Forms.Button startButton;
    private System.Windows.Forms.Label hintLabel;
}
