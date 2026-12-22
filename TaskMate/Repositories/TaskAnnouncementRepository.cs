
using System.Data;
using TaskMate.Utilities;

namespace TaskMate.Repositories;

public class TaskAnnouncementRepository
{
    private const string AnnounceDate = "COALESCE(due_date, start_date)";

    public DataTable GetAll(int userId)
    {
        return Database.Query($"""
            SELECT title AS Title,
                   COALESCE(description, '') AS Message,
                   {AnnounceDate} AS Date
            FROM tasks
            WHERE user_id=@uid AND status<>'Completed'
            ORDER BY {AnnounceDate} IS NULL, {AnnounceDate}
            """,
            Database.P("@uid", userId));
    }

    public DataTable GetPending(int userId)
    {
        return Database.Query($"""
            SELECT task_id, title, {AnnounceDate} AS announce_date
            FROM tasks
            WHERE user_id=@uid
              AND status<>'Completed'
              AND {AnnounceDate} < @tomorrow
              AND (announced_for IS NULL
                   OR announced_for <> DATE({AnnounceDate}))
            ORDER BY {AnnounceDate}
            """,
            Database.P("@uid", userId),
            Database.P("@tomorrow", DateTime.Today.AddDays(1)));
    }

    public void MarkAnnounced(DataTable tasks, int userId)
    {
        foreach (DataRow row in tasks.Rows)
        {
            Database.Execute(
                $"UPDATE tasks SET announced_for=DATE({AnnounceDate}) WHERE task_id=@id AND user_id=@uid",
                Database.P("@id", row["task_id"]),
                Database.P("@uid", userId));
        }
    }
}
