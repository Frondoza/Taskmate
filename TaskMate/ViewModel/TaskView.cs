
using MySqlConnector;
using TaskMate.Utilities;
using TaskMate.Repositories;

namespace TaskMate.ViewModel;

public partial class TaskView : UserControl
{
    private readonly DataGridView grid = new();
    private readonly Label emptyLabel = new() { Text = "No tasks yet. Select Add Task to get started.", AutoSize = true, Anchor = AnchorStyles.None };
    private readonly Button editButton = UiHelpers.Button("Edit");
    private readonly Button deleteButton = UiHelpers.Button("Delete");
    private readonly Button doneButton = UiHelpers.Button("Mark Complete");
    private readonly TaskRepository taskRepository = new();

    /// <summary>Raised after tasks are added or edited.</summary>
    public event EventHandler? TasksChanged;

    public TaskView()
    {
        InitializeComponent();
        BuildUi();
        LoadTasks();
    }

    private void BuildUi()
    {
        Controls.Clear();
        BackColor = Theme.Surface;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), RowCount = 3, ColumnCount = 1 };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var heading = UiHelpers.Heading("My Tasks");
        root.Controls.Add(heading, 0, 0);
        root.Controls.Add(UiHelpers.ButtonRow(false, editButton, deleteButton, doneButton), 0, 1);
        UiHelpers.StyleGrid(grid);
        root.Controls.Add(grid, 0, 2);
        Controls.Add(root);
        editButton.Click += (_, _) => EditTask();
        deleteButton.Click += (_, _) => DeleteTask();
        doneButton.Click += (_, _) => MarkComplete();
        grid.CellDoubleClick += (_, _) => EditTask();
    }

    /// <summary>Opens the pop-up window for adding tasks and managing categories.</summary>
    public void ShowActions()
    {
        using var actions = new TaskActionsView();
        using var dialog = CreateDialog("Task Options", actions, new Size(580, 540));
        actions.Categories.CategoriesChanged += (_, _) => LoadTasks();
        actions.Editor.Cancelled += (_, _) => dialog.Close();
        actions.Editor.Saved += (_, _) =>
        {
            if (AddTask(actions.Editor))
                dialog.DialogResult = DialogResult.OK;
        };

        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
            TasksChanged?.Invoke(this, EventArgs.Empty);
    }

    private static Form CreateDialog(string text, Control content, Size size)
    {
        var dialog = new Form
        {
            Text = text,
            ClientSize = size,
            StartPosition = FormStartPosition.CenterParent,
            ShowInTaskbar = false,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        content.Dock = DockStyle.Fill;
        dialog.Controls.Add(content);
        return dialog;
    }

    private int? SelectedId()
    {
        if (grid.CurrentRow?.Cells["task_id"].Value is null)
            return null;

        return Convert.ToInt32(grid.CurrentRow.Cells["task_id"].Value);
    }

    private void LoadTasks()
    {
        try
        {
            grid.DataSource = taskRepository.GetTasks(UserSession.UserId ?? 0);

            var idColumn = grid.Columns["task_id"];

            if (idColumn != null)
                idColumn.Visible = false;

            if (grid.Columns["Due"] is { } due)
                due.FillWeight = 150;

            emptyLabel.Visible = grid.Rows.Count == 0;
        }
        catch (Exception ex)
        {
            ShowDbError(ex);
        }
    }

    private bool AddTask(TaskEditorView editor)
    {
        try
        {
            Database.Execute("""
                INSERT INTO tasks(user_id,category_id,title,description,priority,status,start_date,due_date)
                VALUES(@uid,@category,@title,@description,@priority,@status,@start,@due)
                """,
                Database.P("@category", editor.CategoryId),
                Database.P("@title", editor.TaskTitle),
                Database.P("@description", editor.Description),
                Database.P("@priority", editor.Priority),
                Database.P("@status", editor.Status),
                Database.P("@start", editor.StartDate),
                Database.P("@due", editor.DueDate),
                Database.P("@uid", UserSession.UserId));

            LoadTasks();
            return true;
        }
        catch (Exception ex)
        {
            ShowDbError(ex);
            return false;
        }
    }

    private void EditTask()
    {
        var id = SelectedId();
        if (id is null) { MessageBox.Show("Select a task first."); return; }

        var data = Database.Query(
            "SELECT * FROM tasks WHERE task_id=@id AND user_id=@uid",
            Database.P("@id", id),
            Database.P("@uid", UserSession.UserId));

        if (data.Rows.Count == 0) return;

        var row = data.Rows[0];

        using var editor = new TaskEditorView(
            Convert.ToInt32(row["category_id"] is DBNull ? 0 : row["category_id"]),
            row["title"].ToString()!,
            row["description"] is DBNull ? "" : row["description"].ToString()!,
            row["priority"].ToString()!,
            row["status"].ToString()!,
            row["start_date"] is DBNull ? null : Convert.ToDateTime(row["start_date"]),
            row["due_date"] is DBNull ? null : Convert.ToDateTime(row["due_date"]));

        using var dialog = CreateDialog("Edit Task", editor, new Size(510, 460));

        editor.Saved += (_, _) => dialog.DialogResult = DialogResult.OK;
        editor.Cancelled += (_, _) => dialog.Close();

        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

        Database.Execute("""
            UPDATE tasks SET category_id=@category,title=@title,description=@description,priority=@priority,
            status=@status,start_date=@start,due_date=@due WHERE task_id=@id AND user_id=@uid
            """,
            Database.P("@category", editor.CategoryId),
            Database.P("@title", editor.TaskTitle),
            Database.P("@description", editor.Description),
            Database.P("@priority", editor.Priority),
            Database.P("@status", editor.Status),
            Database.P("@start", editor.StartDate),
            Database.P("@due", editor.DueDate),
            Database.P("@id", id),
            Database.P("@uid", UserSession.UserId));

        LoadTasks();
        TasksChanged?.Invoke(this, EventArgs.Empty);
    }

    private void DeleteTask()
    {
        var id = SelectedId();
        if (id is null) { MessageBox.Show("Select a task first."); return; }

        if (MessageBox.Show("Delete this task?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        Database.Execute(
            "DELETE FROM tasks WHERE task_id=@id AND user_id=@uid",
            Database.P("@id", id),
            Database.P("@uid", UserSession.UserId));

        LoadTasks();
    }

    private void MarkComplete()
    {
        var id = SelectedId();
        if (id is null) { MessageBox.Show("Select a task first."); return; }

        Database.Execute(
            "UPDATE tasks SET status='Completed' WHERE task_id=@id AND user_id=@uid",
            Database.P("@id", id),
            Database.P("@uid", UserSession.UserId));

        LoadTasks();
    }

    private void label2_Click(object? sender, EventArgs e) { }

    private void AddScheduleBtn_Click(object? sender, EventArgs e)
    {
        var schedule = new ScheduleView { Dock = DockStyle.Fill };
        Parent?.Controls.Add(schedule);
        schedule.BringToFront();
    }

    private static void ShowDbError(Exception ex) =>
        MessageBox.Show("Could not complete the database operation.\n\n" + ex.Message,
            "TaskMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
