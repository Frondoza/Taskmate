
using System;
using System.Media;
using System.Windows.Forms;
using TaskMate.Repositories;

namespace TaskMate.Utilities;

internal sealed class DeadlineReminder : IDisposable
{
    private readonly System.Windows.Forms.Timer timer = new()
    {
        Interval = 10000
    };

    private readonly Form owner;
    private readonly TaskReminderRepository repository = new();
    private bool checking;

    public DeadlineReminder(Form owner)
    {
        this.owner = owner;

        repository.Initialize();

        timer.Tick += (_, _) => CheckReminders();
    }

    public void Start()
    {
        CheckReminders();
        timer.Start();
    }

    private void CheckReminders()
    {
        if (checking || owner.IsDisposed || !owner.Visible)
            return;

        checking = true;

        try
        {
            CheckDailyReminder();
            CheckDeadlineAlerts();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
        finally
        {
            checking = false;
        }
    }

    private void CheckDailyReminder()
    {
        DateTime now = DateTime.Now;

        if (now.TimeOfDay < new TimeSpan(12, 0, 0))
            return;

        int userId = UserSession.UserId ?? 0;

        if (userId == 0)
            return;

        string today = now.ToString("yyyy-MM-dd");

        if (repository.ReminderExists(userId, 0, "Daily", today))
            return;

        int total = repository.CountPendingTasks(userId);

        repository.SaveReminder(userId, 0, "Daily", today);

        SystemSounds.Exclamation.Play();

        MessageBox.Show(
            owner,
            total > 0
                ? $"You have {total} pending task(s). Time to work on them!"
                : "Take a moment to review your tasks today!",
            "Your Daily Task Reminder",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void CheckDeadlineAlerts()
    {
        int userId = UserSession.UserId ?? 0;

        if (userId == 0)
            return;

        var tasks = repository.GetDueTasks(userId);

        foreach (System.Data.DataRow task in tasks.Rows)
        {
            int taskId = Convert.ToInt32(task["task_id"]);
            DateTime dueDate = Convert.ToDateTime(task["due_date"]);
            string key = dueDate.ToString("yyyy-MM-dd HH:mm:ss");

            if (repository.ReminderExists(
                userId, taskId, "Deadline", key))
                continue;

            repository.SaveReminder(
                userId, taskId, "Deadline", key);

            SystemSounds.Exclamation.Play();

            MessageBox.Show(
                owner,
                $"The deadline for \"{task["title"]}\" has arrived!",
                "Task Deadline Alert",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    public void Dispose()
    {
        timer.Stop();
        timer.Dispose();
    }
}
