
using System.Data;
using TaskMate.Utilities;

namespace TaskMate.Repositories;

public class TaskReminderRepository
{
    public void Initialize()
    {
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
    }

    public bool ReminderExists(
        int userId,
        int taskId,
        string reminderType,
        string reminderKey)
    {
        var result = Database.Query("""
            SELECT log_id
            FROM task_reminder_logs
            WHERE user_id=@uid
              AND task_id=@taskId
              AND reminder_type=@type
              AND reminder_key=@key
            """,
            Database.P("@uid", userId),
            Database.P("@taskId", taskId),
            Database.P("@type", reminderType),
            Database.P("@key", reminderKey));

        return result.Rows.Count > 0;
    }

    public int CountPendingTasks(int userId)
    {
        var result = Database.Query("""
            SELECT COUNT(*) AS total
            FROM tasks
            WHERE user_id=@uid AND status<>'Completed'
            """,
            Database.P("@uid", userId));

        return Convert.ToInt32(result.Rows[0]["total"]);
    }

    public DataTable GetDueTasks(int userId)
    {
        return Database.Query("""
            SELECT task_id, title, due_date
            FROM tasks
            WHERE user_id=@uid
              AND status<>'Completed'
              AND due_date IS NOT NULL
              AND due_date<=NOW()
            """,
            Database.P("@uid", userId));
    }

    public void SaveReminder(
        int userId,
        int taskId,
        string reminderType,
        string reminderKey)
    {
        Database.Execute("""
            INSERT IGNORE INTO task_reminder_logs
            (user_id, task_id, reminder_type, reminder_key)
            VALUES (@uid, @taskId, @type, @key)
            """,
            Database.P("@uid", userId),
            Database.P("@taskId", taskId),
            Database.P("@type", reminderType),
            Database.P("@key", reminderKey));
    }
}
