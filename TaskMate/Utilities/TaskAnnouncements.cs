using System.Data;

namespace TaskMate.Utilities;

/// <summary>
/// Announcements are generated from tasks. A task is announced on its due date,
/// or on its start date when it has no due date.
/// </summary>
internal static class TaskAnnouncements
{
    private const string AnnounceDate = "COALESCE(due_date, start_date)";

    /// <summary>Every unfinished task, soonest first, ready to show in the grid.</summary>
    public static DataTable GetAll()
    {
        var table = Database.Query($"""
            SELECT title AS Title, COALESCE(description, '') AS Message, {AnnounceDate} AS Date
            FROM tasks WHERE user_id=@uid AND status<>'Completed'
            ORDER BY {AnnounceDate} IS NULL, {AnnounceDate}
            """, Database.P("@uid", UserSession.UserId));
        table.Columns.Add("Announcement", typeof(string));
        foreach (DataRow row in table.Rows)
            row["Announcement"] = Describe(row["Date"] is DBNull ? null : Convert.ToDateTime(row["Date"]));
        return table;
    }

    /// <summary>Unfinished tasks whose day has come and that were not announced for that day yet.</summary>
    public static DataTable GetPending() => Database.Query($"""
        SELECT task_id, title, {AnnounceDate} AS announce_date
        FROM tasks WHERE user_id=@uid AND status<>'Completed' AND {AnnounceDate} < @tomorrow
          AND (announced_for IS NULL OR announced_for <> DATE({AnnounceDate}))
        ORDER BY {AnnounceDate}
        """, Database.P("@tomorrow", DateTime.Today.AddDays(1)), Database.P("@uid", UserSession.UserId));

    /// <summary>Remembers the announced day, so changing a task's date announces it again.</summary>
    public static void MarkAnnounced(DataTable tasks)
    {
        foreach (DataRow row in tasks.Rows)
            Database.Execute($"UPDATE tasks SET announced_for=DATE({AnnounceDate}) WHERE task_id=@id AND user_id=@uid",
                Database.P("@id", row["task_id"]), Database.P("@uid", UserSession.UserId));
    }

    public static string Describe(DateTime? date)
    {
        if (date is null) return "No date set";
        int days = (date.Value.Date - DateTime.Today).Days;
        return days switch
        {
            0 => "Today",
            1 => "Tomorrow",
            > 1 => $"In {days} days",
            -1 => "Overdue by 1 day",
            _ => $"Overdue by {-days} days"
        };
    }
}
