
using System.Data;
using TaskMate.Utilities;

namespace TaskMate.Repositories;

public class TaskRepository
{
    public DataTable GetTasks(int userId)
    {
        return Database.Query("""
            SELECT t.task_id, t.title AS Task,
                   COALESCE(c.category_name, 'Uncategorized') AS Category,
                   t.priority AS Priority, t.status AS Status,
                   t.due_date AS Due
            FROM tasks t
            LEFT JOIN categories c ON c.category_id = t.category_id
            WHERE t.user_id = @uid
            ORDER BY
                CASE t.status
                    WHEN 'Pending' THEN 0
                    WHEN 'In Progress' THEN 1
                    ELSE 2
                END,
                t.due_date IS NULL, t.due_date;
            """, Database.P("@uid", userId));
    }
}
