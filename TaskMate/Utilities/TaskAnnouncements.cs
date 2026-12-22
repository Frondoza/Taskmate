
using System.Data;
using TaskMate.Repositories;
using TaskMate.Utilities;

namespace TaskMate.Utilities;

internal static class TaskAnnouncements
{
    private static readonly TaskAnnouncementRepository repository = new();

    public static DataTable GetAll()
    {
        var table = repository.GetAll(UserSession.UserId ?? 0);

        table.Columns.Add("Announcement", typeof(string));

        foreach (DataRow row in table.Rows)
        {
            row["Announcement"] = Describe(
                row["Date"] is DBNull
                    ? null
                    : Convert.ToDateTime(row["Date"]));
        }

        return table;
    }

    public static DataTable GetPending()
    {
        return repository.GetPending(UserSession.UserId ?? 0);
    }

    public static void MarkAnnounced(DataTable tasks)
    {
        repository.MarkAnnounced(tasks, UserSession.UserId ?? 0);
    }

    public static string Describe(DateTime? date)
    {
        if (date is null)
            return "No date set";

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
