using TaskMate.Utilities;

namespace TaskMate.ViewModel;

/// <summary>The user icon and name in the header. Clicking it opens the Account and Log out buttons.</summary>
internal sealed class UserMenuButton : Button
{
    public event EventHandler? AccountClicked;
    public event EventHandler? LogOutClicked;

    private readonly ToolStripDropDown menu = new() { Padding = new Padding(1), BackColor = Theme.Accent, DropShadowEnabled = true };

    public UserMenuButton(string userName)
    {
        UseMnemonic = false; // Shows "&" in names as typed.
        AutoEllipsis = true;
        Font = new Font("Segoe UI Semibold", 10f);
        Image = UiHelpers.UserIcon(32);
        TextImageRelation = TextImageRelation.ImageBeforeText;
        ImageAlign = TextAlign = ContentAlignment.MiddleLeft;
        UiHelpers.StyleButton(this, primary: false);
        BackColor = Theme.Cream;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseOverBackColor = Theme.AccentLight;
        SetName(userName);

        var items = new FlowLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, BackColor = Theme.Surface, Margin = Padding.Empty, Padding = new Padding(4)
        };
        items.Controls.Add(MenuItem("Account", () => AccountClicked?.Invoke(this, EventArgs.Empty)));
        items.Controls.Add(MenuItem("Log out", () => LogOutClicked?.Invoke(this, EventArgs.Empty)));
        menu.Items.Add(new ToolStripControlHost(items) { Margin = Padding.Empty, Padding = Padding.Empty });
        Click += (_, _) => menu.Show(this, new Point(0, Height + 4));
    }

    public void SetName(string userName)
    {
        Text = userName;
        Size = new Size(Math.Min(TextRenderer.MeasureText(userName, Font).Width + 62, 280), 42);
    }

    private Button MenuItem(string text, Action onClick)
    {
        var button = UiHelpers.Button(text);
        button.AutoSize = false;
        button.Size = new Size(152, 36);
        button.Margin = Padding.Empty;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => { menu.Close(); onClick(); };
        return button;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { menu.Dispose(); Image?.Dispose(); }
        base.Dispose(disposing);
    }
}
