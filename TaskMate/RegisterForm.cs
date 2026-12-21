using TaskMate.Utilities;

namespace TaskMate
{
    public partial class RegisterForm : Form
    {
        private readonly TextBox txtName = new();
        private readonly TextBox txtEmail = new();
        private readonly TextBox txtPassword = new() { UseSystemPasswordChar = true };
        private readonly TextBox txtConfirmPassword = new() { UseSystemPasswordChar = true };
        private readonly AuthCard card;

        internal string Email => txtEmail.Text.Trim();

        public RegisterForm()
        {
            InitializeComponent();
            Text = "TaskMate - Register";
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            ShowInTaskbar = false;

            card = new AuthCard("Create account", "Set up your TaskMate account", "Register", "Already have an account? Log in",
                ("Name", txtName), ("Email", txtEmail), ("Password", txtPassword), ("Confirm password", txtConfirmPassword));
            card.ShowIn(this);
            card.SubmitButton.Click += BtnRegister_Click;
            card.Link.LinkClicked += (_, _) => Close();
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                card.ShowError("Please complete all fields.");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                card.ShowError("Passwords do not match.");
                return;
            }

            bool registered = AuthService.Register(
                txtName.Text.Trim(),
                Email,
                txtPassword.Text
            );

            if (!registered)
            {
                card.ShowError("This email is already registered.");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
