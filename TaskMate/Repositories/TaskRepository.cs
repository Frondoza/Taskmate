
using System.Data;
using TaskMate.Utilities;

namespace TaskMate.Repositories;

public class TaskRepository
{
    // Get all tasks belonging to a user.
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

    // Get one task for editing.
    public DataTable GetTask(int taskId, int userId)
    {
        return Database.Query(
            "SELECT * FROM tasks WHERE task_id=@id AND user_id=@uid",
            Database.P("@id", taskId),
            Database.P("@uid", userId));
    }

    // Add a new task.
    public void AddTask(
        int userId, object? categoryId,
        string title, string description,
        string priority, string status,
        DateTime? startDate, DateTime? dueDate)
    {
        Database.Execute("""
            INSERT INTO tasks
            (user_id, category_id, title, description, priority, status, start_date, due_date)
            VALUES
            (@uid, @category, @title, @description, @priority, @status, @start, @due)
            """,
            Database.P("@uid", userId),
            Database.P("@category", categoryId),
            Database.P("@title", title),
            Database.P("@description", description),
            Database.P("@priority", priority),
            Database.P("@status", status),
            Database.P("@start", startDate),
            Database.P("@due", dueDate));
    }

    // Update an existing task.
    public void UpdateTask(
        int taskId, int userId, object? categoryId,
        string title, string description,
        string priority, string status,
        DateTime? startDate, DateTime? dueDate)
    {
        Database.Execute("""
            UPDATE tasks
            SET category_id=@category,
                title=@title,
                description=@description,
                priority=@priority,
                status=@status,
                start_date=@start,
                due_date=@due
            WHERE task_id=@id AND user_id=@uid
            """,
            Database.P("@category", categoryId),
            Database.P("@title", title),
            Database.P("@description", description),
            Database.P("@priority", priority),
            Database.P("@status", status),
            Database.P("@start", startDate),
            Database.P("@due", dueDate),
            Database.P("@id", taskId),
            Database.P("@uid", userId));
    }

    // Delete a task.
    public void DeleteTask(int taskId, int userId)
    {
        Database.Execute(
            "DELETE FROM tasks WHERE task_id=@id AND user_id=@uid",
            Database.P("@id", taskId),
            Database.P("@uid", userId));
    }

    // Mark a task as completed.
    public void CompleteTask(int taskId, int userId)
    {
        Database.Execute(
            "UPDATE tasks SET status='Completed' WHERE task_id=@id AND user_id=@uid",
            Database.P("@id", taskId),
            Database.P("@uid", userId));
    }
}
