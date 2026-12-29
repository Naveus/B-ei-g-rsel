namespace RecyclingTracker.App.Forms;

public partial class WelcomeForm : BaseForm
{
    public WelcomeForm() => InitializeComponent();

    private void Start_Click(object? sender, EventArgs e) => DialogResult = DialogResult.OK;
}
