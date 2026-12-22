using TaskMate.Utilities;

namespace TaskMate.ViewModel;

public partial class Announcement : UserControl
{
    private readonly DataGridView grid = new();

    public Announcement()
    {
        InitializeComponent();
        BuildUi();
        LoadAnnouncements();
    }

    private void BuildUi()
    {
        Controls.Clear(); BackColor = Theme.Surface;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), RowCount = 2 };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(UiHelpers.Heading("Announcements"), 0, 0);
        UiHelpers.StyleGrid(grid); root.Controls.Add(grid, 0, 1); Controls.Add(root);
    }

    public void LoadAnnouncements()
    {
        grid.DataSource = TaskAnnouncements.GetAll();
    }
}
