using TaskMate.Utilities;

namespace TaskMate.ViewModel;

/// <summary>
/// Shown in a pop-up window by "Add Task" at the top of the Tasks tab.
/// The buttons on top choose what the panel below them shows.
/// </summary>
internal sealed class TaskActionsView : UserControl
{
    private readonly Button addButton = UiHelpers.Button("Add Task");
    private readonly Button categoriesButton = UiHelpers.Button("Manage Categories");
    private readonly Panel content = new() { Dock = DockStyle.Fill, BackColor = Theme.Surface, Margin = Padding.Empty };

    public TaskEditorView Editor { get; } = new() { Dock = DockStyle.Fill };
    public CategoryManagerView Categories { get; } = new() { Dock = DockStyle.Fill };

    public TaskActionsView()
    {
        BackColor = Theme.Cream;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), RowCount = 2, ColumnCount = 1 };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        content.Controls.AddRange(new Control[] { Editor, Categories });
        root.Controls.Add(UiHelpers.ButtonRow(false, addButton, categoriesButton), 0, 0);
        root.Controls.Add(content, 0, 1);
        Controls.Add(root);

        addButton.Click += (_, _) => ShowTab(Editor, addButton);
        categoriesButton.Click += (_, _) => ShowTab(Categories, categoriesButton);
        Categories.CategoriesChanged += (_, _) => Editor.RefreshCategories();
        ShowTab(Editor, addButton);
    }

    // Both controls stay loaded, so switching tabs keeps what was typed.
    private void ShowTab(Control view, Button selected)
    {
        Editor.Visible = view == Editor;
        Categories.Visible = view == Categories;
        foreach (var button in new[] { addButton, categoriesButton })
            UiHelpers.StyleButton(button, primary: button == selected);
    }
}
