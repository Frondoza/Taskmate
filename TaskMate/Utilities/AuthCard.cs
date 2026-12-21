namespace TaskMate.Utilities;

/// <summary>The shared look of the Login and Register windows: a white card on a cream background.</summary>
internal sealed class AuthCard : TableLayoutPanel
{
    private readonly Label message = new()
    {
        Dock = DockStyle.Fill, Margin = Padding.Empty, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9f)
    };

    public Button SubmitButton { get; }
    public LinkLabel Link { get; }

    public AuthCard(string heading, string subtitle, string submitText, string linkText, params (string Label, TextBox Input)[] fields)
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Surface;
        Padding = new Padding(32, 28, 32, 24);
        ColumnCount = 1;
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(CenteredLabel(heading, new Font("Segoe UI", 18, FontStyle.Bold)), 40);
        AddRow(CenteredLabel(subtitle, new Font("Segoe UI", 9.5f)), 38);
        foreach (var (label, input) in fields)
        {
            AddRow(new Label { Text = label, Dock = DockStyle.Fill, Margin = Padding.Empty, ForeColor = Theme.Text, Font = new Font("Segoe UI", 9.5f) }, 22);
            input.Dock = DockStyle.Fill;
            input.Margin = Padding.Empty;
            input.Font = new Font("Segoe UI", 11);
            input.ForeColor = Theme.Text;
            input.TextChanged += (_, _) => message.Text = "";
            AddRow(input, 40);
        }
        AddRow(message, 30);

        SubmitButton = UiHelpers.Button(submitText, primary: true);
        SubmitButton.Dock = DockStyle.Fill;
        SubmitButton.Margin = Padding.Empty;
        AddRow(SubmitButton, 38);

        Link = new LinkLabel
        {
            Text = linkText, Dock = DockStyle.Fill, Margin = Padding.Empty, TextAlign = ContentAlignment.BottomCenter,
            Font = new Font("Segoe UI", 9.5f), LinkColor = Theme.Text, ActiveLinkColor = Theme.AccentHover, LinkBehavior = LinkBehavior.HoverUnderline
        };
        AddRow(Link, 34);
    }

    /// <summary>Puts the card in a window sized to fit it.</summary>
    public void ShowIn(Form form)
    {
        form.BackColor = Theme.Cream;
        form.Padding = new Padding(24);
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.MaximizeBox = false;
        form.ClientSize = new Size(400, (int)RowStyles.Cast<RowStyle>().Sum(row => row.Height) + Padding.Vertical + form.Padding.Vertical);
        form.AcceptButton = SubmitButton; // Pressing Enter submits.
        form.Controls.Add(this);
    }

    public void ShowError(string text)
    {
        message.ForeColor = Color.Firebrick;
        message.Text = text;
    }

    public void ShowSuccess(string text)
    {
        message.ForeColor = Color.ForestGreen;
        message.Text = text;
    }

    private void AddRow(Control control, int height)
    {
        RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        Controls.Add(control, 0, RowStyles.Count - 1);
    }

    private static Label CenteredLabel(string text, Font font) => new()
    {
        Text = text, Dock = DockStyle.Fill, Margin = Padding.Empty, TextAlign = ContentAlignment.TopCenter, ForeColor = Theme.Text, Font = font
    };
}
