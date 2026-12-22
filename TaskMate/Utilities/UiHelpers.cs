using System.Data;
using System.Drawing.Drawing2D;

namespace TaskMate.Utilities;

internal static class UiHelpers
{
    public static void StyleGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.AllowUserToResizeRows = false;
        grid.Margin = Padding.Empty;
        grid.BackgroundColor = Theme.Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Theme.Line;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 38;
        grid.RowTemplate.Height = 36;
        grid.Font = new Font("Segoe UI", 9.5f);
        var header = grid.ColumnHeadersDefaultCellStyle;
        header.BackColor = header.SelectionBackColor = Theme.Cream;
        header.ForeColor = header.SelectionForeColor = Theme.Text;
        header.Font = new Font("Segoe UI Semibold", 9.5f);
        header.Padding = new Padding(6, 0, 6, 0);
        var cell = grid.DefaultCellStyle;
        cell.ForeColor = cell.SelectionForeColor = Theme.Text;
        cell.SelectionBackColor = Theme.AccentLight;
        cell.Padding = new Padding(6, 0, 6, 0);
        cell.Format = "dd MMM yyyy, h:mm tt"; // Only affects date columns.
    }

    /// <summary>Primary buttons are orange; the others are white with an orange outline.</summary>
    public static Button Button(string text, bool primary = false)
    {
        var button = new Button
        {
            Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(88, 34),
            Padding = new Padding(10, 0, 10, 0), Font = new Font("Segoe UI", 9.5f)
        };
        StyleButton(button, primary);
        return button;
    }

    public static void StyleButton(Button button, bool primary)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.Cursor = Cursors.Hand;
        button.ForeColor = Theme.Text;
        button.BackColor = primary ? Theme.Accent : Theme.Surface;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = Theme.Accent;
        button.FlatAppearance.MouseOverBackColor = primary ? Theme.AccentHover : Theme.Cream;
        button.FlatAppearance.MouseDownBackColor = primary ? Theme.AccentHover : Theme.AccentLight;
    }

    /// <summary>A row of evenly spaced buttons. When aligned right, the first one is rightmost.</summary>
    public static FlowLayoutPanel ButtonRow(bool alignRight, params Control[] controls)
    {
        var row = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 0, 0, 14),
            FlowDirection = alignRight ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
        };
        foreach (var control in controls)
            control.Margin = alignRight ? new Padding(10, 0, 0, 0) : new Padding(0, 0, 10, 0);
        row.Controls.AddRange(controls);
        return row;
    }

    /// <summary>A label and its input on one line of a two-column form.</summary>
    public static void AddField(TableLayoutPanel layout, int row, string label, Control input, int height = 42)
    {
        bool multiline = input is TextBox { Multiline: true };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        input.Dock = multiline ? DockStyle.Fill : DockStyle.None;
        if (!multiline) input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        input.Margin = multiline ? new Padding(0, 6, 0, 8) : Padding.Empty;
        input.Font = new Font("Segoe UI", 9.5f);
        layout.Controls.Add(new Label
        {
            Text = label, AutoSize = true, ForeColor = Theme.Text, Font = new Font("Segoe UI", 9.5f),
            Anchor = multiline ? AnchorStyles.Left | AnchorStyles.Top : AnchorStyles.Left,
            Margin = multiline ? new Padding(0, 8, 0, 0) : Padding.Empty
        }, 0, row);
        layout.Controls.Add(input, 1, row);
    }

    /// <summary>A white person on an orange circle.</summary>
    public static Bitmap UserIcon(int size)
    {
        var icon = new Bitmap(size, size);
        using var g = Graphics.FromImage(icon);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var circle = new GraphicsPath();
        circle.AddEllipse(0, 0, size - 1, size - 1);
        using var background = new SolidBrush(Theme.Accent);
        g.FillPath(background, circle);
        g.SetClip(circle);
        g.FillEllipse(Brushes.White, size * 0.34f, size * 0.20f, size * 0.32f, size * 0.32f);
        g.FillEllipse(Brushes.White, size * 0.20f, size * 0.58f, size * 0.60f, size * 0.60f);
        return icon;
    }

    public static Label Heading(string text) =>
        new() { Text = text, AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Theme.Text, Margin = new Padding(0, 0, 0, 14) };

    public static bool EditRecord(string title, string initialTitle, string initialDescription,
        out string newTitle, out string newDescription)
    {
        using var form = new Form { Text = title, Width = 440, Height = 300, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), ColumnCount = 1, RowCount = 5 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var titleBox = new TextBox { Dock = DockStyle.Fill, Text = initialTitle };
        var descriptionBox = new TextBox { Dock = DockStyle.Fill, Multiline = true, Text = initialDescription, ScrollBars = ScrollBars.Vertical };
        layout.Controls.Add(new Label { Text = "Title", AutoSize = true }, 0, 0);
        layout.Controls.Add(titleBox, 0, 1);
        layout.Controls.Add(new Label { Text = "Description / message", AutoSize = true, Padding = new Padding(0, 8, 0, 0) }, 0, 2);
        layout.Controls.Add(descriptionBox, 0, 3);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true };
        var save = Button("Save");
        var cancel = Button("Cancel");
        save.DialogResult = DialogResult.OK;
        cancel.DialogResult = DialogResult.Cancel;
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons, 0, 4);
        form.Controls.Add(layout);
        form.AcceptButton = save;
        form.CancelButton = cancel;
        bool ok = form.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(titleBox.Text);
        newTitle = titleBox.Text.Trim();
        newDescription = descriptionBox.Text.Trim();
        return ok;
    }
}
