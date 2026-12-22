
using System.Data;
using TaskMate.Utilities;

namespace TaskMate.Repositories;

public class ScheduleRepository
{
    // Get all schedules belonging to a user.
    public DataTable GetSchedules(int userId)
    {
        return Database.Query("""
            SELECT schedule_id, title AS Title,
                   description AS Description,
                   start_time AS Start,
                   end_time AS End
            FROM schedules
            WHERE user_id=@uid
            ORDER BY start_time
            """,
            Database.P("@uid", userId));
    }

    // Get one schedule for editing.
    public DataTable GetSchedule(int scheduleId, int userId)
    {
        return Database.Query(
            "SELECT * FROM schedules WHERE schedule_id=@id AND user_id=@uid",
            Database.P("@id", scheduleId),
            Database.P("@uid", userId));
    }

    // Add a schedule.
    public void AddSchedule(
        int userId,
        string title,
        string description,
        DateTime start,
        DateTime end)
    {
        Database.Execute("""
            INSERT INTO schedules
            (user_id, title, description, start_time, end_time)
            VALUES (@uid, @t, @d, @s, @e)
            """,
            Database.P("@uid", userId),
            Database.P("@t", title),
            Database.P("@d", description),
            Database.P("@s", start),
            Database.P("@e", end));
    }

    // Update a schedule.
    public void UpdateSchedule(
        int scheduleId,
        int userId,
        string title,
        string description,
        DateTime start,
        DateTime end)
    {
        Database.Execute("""
            UPDATE schedules
            SET title=@t,
                description=@d,
                start_time=@s,
                end_time=@e
            WHERE schedule_id=@id AND user_id=@uid
            """,
            Database.P("@t", title),
            Database.P("@d", description),
            Database.P("@s", start),
            Database.P("@e", end),
            Database.P("@id", scheduleId),
            Database.P("@uid", userId));
    }

    // Delete a schedule.
    public void DeleteSchedule(int scheduleId, int userId)
    {
        Database.Execute(
            "DELETE FROM schedules WHERE schedule_id=@id AND user_id=@uid",
            Database.P("@id", scheduleId),
            Database.P("@uid", userId));
    }
}
