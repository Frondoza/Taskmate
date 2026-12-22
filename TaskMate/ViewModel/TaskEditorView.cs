using TaskMate.Utilities;

namespace TaskMate.ViewModel;

/// <summary>The task form, used for both adding and editing.</summary>
internal sealed class TaskEditorView : UserControl
{
    public event EventHandler? Saved;
    public event EventHandler? Cancelled;

    private readonly TextBox title = new() { Dock = DockStyle.Fill };
    private readonly TextBox description = new() { Dock = DockStyle.Fill, Multiline = true, Height = 70, ScrollBars = ScrollBars.Vertical };
    private readonly ComboBox category = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox priority = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox status = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker start = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm", ShowCheckBox = true, Checked = false, Dock = DockStyle.Fill };
    private readonly DateTimePicker due = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm", ShowCheckBox = true, Checked = false, Dock = DockStyle.Fill };

    public string TaskTitle => title.Text.Trim();
    public string Description => description.Text.Trim();
    public int? CategoryId => category.SelectedValue is int id && id > 0 ? id : null;
    public string Priority => priority.Text;
    public string Status => status.Text;
    public DateTime? StartDate => start.Checked ? start.Value : null;
    public DateTime? DueDate => due.Checked ? due.Value : null;

    public TaskEditorView(int categoryId = 0, string taskTitle = "", string desc = "", string prio = "Medium",
        string state = "Pending", DateTime? startDate = null, DateTime? dueDate = null)
    {
        BackColor = Theme.Surface;
        title.Text = taskTitle; description.Text = desc;
        priority.Items.AddRange(new object[] { "Low", "Medium", "High" }); priority.SelectedItem = prio;
        status.Items.AddRange(new object[] { "Pending", "In Progress", "Completed" }); status.SelectedItem = state;
        if (startDate.HasValue) { start.Value = startDate.Value; start.Checked = true; }
        if (dueDate.HasValue) { due.Value = dueDate.Value; due.Checked = true; }
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 2, RowCount = 9 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        UiHelpers.AddField(layout, 0, "Title", title);
        UiHelpers.AddField(layout, 1, "Description", description, 100);
        UiHelpers.AddField(layout, 2, "Category", category);
        UiHelpers.AddField(layout, 3, "Priority", priority);
        UiHelpers.AddField(layout, 4, "Status", status);
        UiHelpers.AddField(layout, 5, "Start date", start);
        UiHelpers.AddField(layout, 6, "Due date", due);
        var save = UiHelpers.Button("Save", true); var cancel = UiHelpers.Button("Cancel");
        save.Click += (_, _) => { if (string.IsNullOrWhiteSpace(title.Text)) { MessageBox.Show("Enter a task title."); return; } if (DueDate.HasValue && StartDate.HasValue && DueDate < StartDate) { MessageBox.Show("Due date must be after the start date."); return; } Saved?.Invoke(this, EventArgs.Empty); };
        cancel.Click += (_, _) => { Cancelled?.Invoke(this, EventArgs.Empty); };
        var buttons = UiHelpers.ButtonRow(true, save, cancel); buttons.Margin = new Padding(0, 12, 0, 0);
        layout.Controls.Add(buttons, 1, 7);
        Controls.Add(layout);
        LoadCategories(categoryId);
    }

    /// <summary>Picks up category changes while keeping the current choice.</summary>
    public void RefreshCategories() => LoadCategories(CategoryId ?? 0);

    private void LoadCategories(int selected)
    {
        var table = Database.Query("SELECT category_id, category_name FROM categories WHERE user_id=@uid ORDER BY category_name", Database.P("@uid", UserSession.UserId));
        var source = table.Copy();
        var uncategorized = source.NewRow(); uncategorized["category_id"] = 0; uncategorized["category_name"] = "Uncategorized"; source.Rows.InsertAt(uncategorized, 0);
        category.DataSource = source; category.DisplayMember = "category_name"; category.ValueMember = "category_id";
        category.SelectedValue = selected;
        if (category.SelectedIndex < 0) category.SelectedIndex = 0; // The selected category was deleted.
    }
}
