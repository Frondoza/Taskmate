
using System;
using System.Data;
using System.Media;
using System.Windows.Forms;

namespace TaskMate.Utilities;

internal sealed class DeadlineReminder : IDisposable
{
    private readonly System.Windows.Forms.Timer timer = new()
    {
        Interval = 10000
    };

    private readonly Form owner;
    private bool checking;

    public DeadlineReminder(Form owner)
    {
        this.owner = owner;

        Database.Execute("""
            CREATE TABLE IF NOT EXISTS task_reminder_logs (
                log_id INT AUTO_INCREMENT PRIMARY KEY,
                user_id INT NOT NULL,
                task_id INT NOT NULL,
                reminder_type VARCHAR(30) NOT NULL,
                reminder_key VARCHAR(30) NOT NULL,
                UNIQUE KEY unique_reminder
                    (user_id, task_id, reminder_type, reminder_key)
            )
            """);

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
        if (userId == 0) return;

        string today = now.ToString("yyyy-MM-dd");

        var existing = Database.Query("""
            SELECT log_id FROM task_reminder_logs
            WHERE user_id=@uid AND task_id=0
              AND reminder_type='Daily' AND reminder_key=@key
            """,
            Database.P("@uid", userId),
            Database.P("@key", today));

        if (existing.Rows.Count > 0)
            return;

        var tasks = Database.Query("""
            SELECT COUNT(*) AS total
            FROM tasks
            WHERE user_id=@uid AND status<>'Completed'
            """,
            Database.P("@uid", userId));

        int total = Convert.ToInt32(tasks.Rows[0]["total"]);

        Database.Execute("""
            INSERT IGNORE INTO task_reminder_logs
            (user_id, task_id, reminder_type, reminder_key)
            VALUES (@uid, 0, 'Daily', @key)
            """,
            Database.P("@uid", userId),
            Database.P("@key", today));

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
        if (userId == 0) return;

        var tasks = Database.Query("""
            SELECT task_id, title, due_date
            FROM tasks
            WHERE user_id=@uid
              AND status<>'Completed'
              AND due_date IS NOT NULL
              AND due_date<=NOW()
            """,
            Database.P("@uid", userId));

        foreach (DataRow task in tasks.Rows)
        {
            int taskId = Convert.ToInt32(task["task_id"]);
            DateTime dueDate = Convert.ToDateTime(task["due_date"]);
            string key = dueDate.ToString("yyyy-MM-dd HH:mm:ss");

            var existing = Database.Query("""
                SELECT log_id FROM task_reminder_logs
                WHERE user_id=@uid AND task_id=@taskId
                  AND reminder_type='Deadline'
                  AND reminder_key=@key
                """,
                Database.P("@uid", userId),
                Database.P("@taskId", taskId),
                Database.P("@key", key));

            if (existing.Rows.Count > 0)
                continue;

            Database.Execute("""
                INSERT IGNORE INTO task_reminder_logs
                (user_id, task_id, reminder_type, reminder_key)
                VALUES (@uid, @taskId, 'Deadline', @key)
                """,
                Database.P("@uid", userId),
                Database.P("@taskId", taskId),
                Database.P("@key", key));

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
