
using TaskMate.Utilities;

namespace TaskMate.ViewModel;

internal sealed class CategoryManagerView : UserControl
{
    /// <summary>Raised after a category is added, edited or deleted.</summary>
    public event EventHandler? CategoriesChanged;

    private readonly DataGridView grid = new();

    public CategoryManagerView()
    {
        BackColor = Theme.Surface;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), RowCount = 2 };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var add = UiHelpers.Button("Add", true);
        var edit = UiHelpers.Button("Edit");
        var delete = UiHelpers.Button("Delete");

        UiHelpers.StyleGrid(grid);
        root.Controls.Add(UiHelpers.ButtonRow(false, add, edit, delete), 0, 0);
        root.Controls.Add(grid, 0, 1);
        Controls.Add(root);

        add.Click += (_, _) => ChangeCategory(false);
        edit.Click += (_, _) => ChangeCategory(true);
        delete.Click += (_, _) => DeleteCategory();

        LoadCategories();
    }

    private int? Id => grid.CurrentRow?.Cells["category_id"].Value is null
        ? null
        : Convert.ToInt32(grid.CurrentRow.Cells["category_id"].Value);

    private void LoadCategories()
    {
        grid.DataSource = Database.Query(
            "SELECT category_id,category_name AS Category,description AS Description FROM categories WHERE user_id=@uid ORDER BY category_name",
            Database.P("@uid", UserSession.UserId));

        var idColumn = grid.Columns["category_id"];

        if (idColumn != null)
            idColumn.Visible = false;
    }

    private void ChangeCategory(bool edit)
    {
        var id = edit ? Id : null;

        if (edit && id is null)
        {
            MessageBox.Show("Select a category.");
            return;
        }

        string name = "", desc = "";

        if (id.HasValue)
        {
            var r = Database.Query(
                "SELECT category_name,description FROM categories WHERE category_id=@id",
                Database.P("@id", id)).Rows[0];

            name = r["category_name"].ToString()!;
            desc = r["description"] is DBNull
                ? ""
                : r["description"].ToString()!;
        }

        using var f = new CategoryEditorForm(name, desc);

        if (f.ShowDialog(this) != DialogResult.OK)
            return;

        if (id.HasValue)
        {
            Database.Execute(
                "UPDATE categories SET category_name=@n,description=@d WHERE category_id=@id AND user_id=@uid",
                Database.P("@n", f.NameValue),
                Database.P("@d", f.DescriptionValue),
                Database.P("@id", id),
                Database.P("@uid", UserSession.UserId));
        }
        else
        {
            Database.Execute(
                "INSERT INTO categories(user_id,category_name,description) VALUES(@uid,@n,@d)",
                Database.P("@n", f.NameValue),
                Database.P("@d", f.DescriptionValue),
                Database.P("@uid", UserSession.UserId));
        }

        LoadCategories();
        CategoriesChanged?.Invoke(this, EventArgs.Empty);
    }

    private void DeleteCategory()
    {
        if (Id is not int id)
        {
            MessageBox.Show("Select a category.");
            return;
        }

        if (MessageBox.Show(
            "Delete this category? Tasks in it will become uncategorized.",
            "Confirm",
            MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        Database.Execute(
            "DELETE FROM categories WHERE category_id=@id AND user_id=@uid",
            Database.P("@id", id),
            Database.P("@uid", UserSession.UserId));

        LoadCategories();
        CategoriesChanged?.Invoke(this, EventArgs.Empty);
    }
}

internal sealed class CategoryEditorForm : Form
{
    private readonly TextBox name = new() { Dock = DockStyle.Fill };
    private readonly TextBox desc = new() { Dock = DockStyle.Fill, Multiline = true };

    public string NameValue => name.Text.Trim();
    public string DescriptionValue => desc.Text.Trim();

    public CategoryEditorForm(string n, string d)
    {
        Text = "Category";
        BackColor = Theme.Surface;
        ClientSize = new Size(440, 240);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        name.Text = n;
        desc.Text = d;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 2,
            RowCount = 3
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        UiHelpers.AddField(panel, 0, "Name", name);
        UiHelpers.AddField(panel, 1, "Description", desc, 90);

        var save = UiHelpers.Button("Save", true);
        var cancel = UiHelpers.Button("Cancel");

        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(name.Text))
            {
                MessageBox.Show("Enter a category name.");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        cancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        var buttons = UiHelpers.ButtonRow(true, save, cancel);
        buttons.Margin = new Padding(0, 12, 0, 0);

        panel.Controls.Add(buttons, 1, 2);
        Controls.Add(panel);
    }
}
