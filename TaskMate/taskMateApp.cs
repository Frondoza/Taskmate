using MySqlConnector;
using System.Data;
using TaskMate.Utilities;
using TaskMate.ViewModel;

namespace TaskMate;

public partial class taskMateApp : Form
{
    private Button tasksButton = null!;
    private Button schedulesButton = null!;
    private readonly System.Windows.Forms.Timer announcementTimer = new() { Interval = 30_000 };
    private readonly DeadlineReminder deadlineReminder;
    private bool announcing;

    public taskMateApp()
    {
        InitializeComponent();
        deadlineReminder = new DeadlineReminder(this);
        Text = "TaskMate";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(850, 600);
        BackColor = Theme.Cream;
        TaskPnl.BackColor = Theme.Surface;
        label2.ForeColor = Theme.Text;
        UiHelpers.StyleButton(AddTaskBtn, primary: true);
        AddNavigationButtons();
        
        AddUserMenu();
        ShowTasks();
        announcementTimer.Tick += (_, _) => AnnounceDueTasks();
        Shown += (_, _) =>
{
    AnnounceDueTasks();
    announcementTimer.Start();
    deadlineReminder.Start();
};
       FormClosed += (_, _) =>
{
    announcementTimer.Dispose();
    deadlineReminder.Dispose();
};
    }

    private void AddNavigationButtons()
    {
        tasksButton = new Button { Text = "Tasks", Location = new Point(12, 152), Size = new Size(136, 36) };

        schedulesButton = new Button { Text = "Schedules", Location = new Point(12, 196), Size = new Size(136, 36) };
        panel1.Controls.Add(tasksButton);
        panel1.Controls.Add(schedulesButton);
        tasksButton.Click += (_, _) => ShowTasks();
        schedulesButton.Click += (_, _) => ShowSchedules();
    }

    private void AddUserMenu()
    {
        var userMenu = new UserMenuButton(UserSession.UserName ?? "") { Location = new Point(16, 11) };
        userMenu.AccountClicked += (_, _) =>
        {
            using var account = new AccountForm();
            account.ShowDialog(this);
            userMenu.SetName(UserSession.UserName ?? ""); // The name may have been changed.
        };
        userMenu.LogOutClicked += (_, _) => { UserSession.Logout(); Close(); }; // Program shows the login window again.
        ViewPanel.Controls.Add(userMenu);
    }

    private void Display(Control view, Button navButton, bool showAddTaskButton = false)
    {
        TaskPnl.Controls.Clear();
        view.Dock = DockStyle.Fill;
        TaskPnl.Controls.Add(view);
        HighlightNavigation(navButton);
        AddTaskBtn.Visible = showAddTaskButton;
    }

    private void HighlightNavigation(Button selected)
    {
        foreach (var button in new[] { Calendar, Announcement, tasksButton, schedulesButton })
        {
            UiHelpers.StyleButton(button, primary: button == selected);
            if (button != selected) button.BackColor = Theme.Cream;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = button == selected ? Theme.Accent : Theme.AccentLight;
            button.Font = new Font("Segoe UI", 9.5f);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(8, 0, 0, 0);
        }
    }

    private void ShowTasks()
    {
        var view = new TaskView();
        view.TasksChanged += (_, _) => AnnounceDueTasks();
        Display(view, tasksButton, true);
    }

    private void ShowSchedules()
    {
        Display(new ScheduleView(), schedulesButton);
    }

    private void Calendar_Click(object? sender, EventArgs e)
    {
        Display(new Calendar(), Calendar);
    }

    private void Announcement_Click(object? sender, EventArgs e)
    {
        Display(new Announcement(), Announcement);
    }

    private void Overview_Click(object? sender, EventArgs e)
    {
        Announcement_Click(sender, e);
    }

    private void Task_Click(object? sender, EventArgs e)
    {
        ShowTasks();
    }

    private void AddTaskBtn_Click(object? sender, EventArgs e)
    {
        TaskPnl.Controls.OfType<TaskView>().FirstOrDefault()?.ShowActions();
    }

    /// <summary>Pops up tasks whose day has come. Each task is announced once per date.</summary>
    private void AnnounceDueTasks()
    {
        // Wait for the next tick if another dialog is open.
        if (announcing || !CanFocus) return;
        announcing = true;
        try
        {
            var pending = TaskAnnouncements.GetPending();
            if (pending.Rows.Count == 0) return;
            var lines = pending.AsEnumerable().Select(row =>
                $"\u2022 {row["title"]} - {TaskAnnouncements.Describe(Convert.ToDateTime(row["announce_date"]))}");
            TaskPnl.Controls.OfType<Announcement>().FirstOrDefault()?.LoadAnnouncements();
            MessageBox.Show(this, string.Join("\n", lines), "Task announcement", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaskAnnouncements.MarkAnnounced(pending);
        }
        catch (MySqlException)
        {
            // Database temporarily unavailable: the timer tries again.
        }
        finally { announcing = false; }
    }
}
