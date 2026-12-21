using MySqlConnector;
using TaskMate.Utilities;

namespace TaskMate;

/// <summary>Shows the logged-in user's details and lets them change their name.</summary>
internal sealed class AccountForm : Form
{
    private readonly TextBox name = Value();
    private readonly TextBox email = Value();
    private readonly Label message = new() { Dock = DockStyle.Fill, Margin = Padding.Empty, ForeColor = Color.Firebrick, Font = new Font("Segoe UI", 9f) };
    private readonly Button closeButton = UiHelpers.Button("Close", primary: true);
    private readonly Button editButton = UiHelpers.Button("Edit name");
    private readonly Button saveButton = UiHelpers.Button("Save", primary: true);
    private readonly Button cancelButton = UiHelpers.Button("Cancel");
    private string savedName;

    public AccountForm()
    {
        Text = "Account"; BackColor = Theme.Surface; ClientSize = new Size(400, 290);
        StartPosition = FormStartPosition.CenterParent; ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;

        var user = Database.Query("SELECT name, email FROM users WHERE user_id=@uid", Database.P("@uid", UserSession.UserId)).Rows[0];
        savedName = user["name"].ToString() ?? "";
        email.Text = user["email"].ToString();

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        var icon = new PictureBox { Image = UiHelpers.UserIcon(72), SizeMode = PictureBoxSizeMode.CenterImage, Dock = DockStyle.Fill };
        layout.Controls.Add(icon, 0, 0);
        layout.SetColumnSpan(icon, 2);
        UiHelpers.AddField(layout, 1, "Name", name);
        UiHelpers.AddField(layout, 2, "Email", email);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.Controls.Add(message, 1, 3);
        var buttons = UiHelpers.ButtonRow(true, closeButton, saveButton, editButton, cancelButton);
        buttons.Margin = Padding.Empty;
        layout.Controls.Add(buttons, 1, 4);
        Controls.Add(layout);

        closeButton.Click += (_, _) => Close();
        editButton.Click += (_, _) => SetEditing(true);
        cancelButton.Click += (_, _) => SetEditing(false);
        saveButton.Click += (_, _) => SaveName();
        name.TextChanged += (_, _) => message.Text = "";
        SetEditing(false);
        ActiveControl = editButton;
    }

    private void SetEditing(bool editing)
    {
        name.Text = savedName;
        name.ReadOnly = !editing;
        name.TabStop = editing;
        name.BorderStyle = editing ? BorderStyle.FixedSingle : BorderStyle.None;
        saveButton.Visible = cancelButton.Visible = editing;
        closeButton.Visible = editButton.Visible = !editing;

        // Enter saves and Esc cancels while editing; otherwise Esc closes the window.
        AcceptButton = editing ? saveButton : null;
        CancelButton = editing ? cancelButton : closeButton;
        cancelButton.DialogResult = DialogResult.None; // Cancelling an edit keeps the window open.
        if (editing) { name.Focus(); name.SelectAll(); }
        else editButton.Focus();
    }

    private void SaveName()
    {
        string newName = name.Text.Trim();
        if (newName.Length == 0) { message.Text = "Enter your name."; return; }
        try
        {
            Database.Execute("UPDATE users SET name=@name WHERE user_id=@uid", Database.P("@name", newName), Database.P("@uid", UserSession.UserId));
        }
        catch (MySqlException)
        {
            message.Text = "Could not save. Check that MySQL is running.";
            return;
        }
        UserSession.Rename(newName);
        savedName = newName;
        SetEditing(false);
    }

    // The database allows names of up to 100 characters.
    private static TextBox Value() => new() { ReadOnly = true, TabStop = false, BorderStyle = BorderStyle.None, BackColor = Theme.Surface, ForeColor = Theme.Text, MaxLength = 100 };
}
