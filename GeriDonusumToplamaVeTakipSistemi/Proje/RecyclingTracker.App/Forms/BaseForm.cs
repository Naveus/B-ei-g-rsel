using RecyclingTracker.App.Ui;

namespace RecyclingTracker.App.Forms;

public class BaseForm : Form
{
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ThemeManager.Apply(this);
    }
}
