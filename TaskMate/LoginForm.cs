using TaskMate.Utilities;

namespace TaskMate
{
    public partial class LoginForm : Form
    {
        private readonly TextBox txtEmail = new();
        private readonly TextBox txtPassword = new() { UseSystemPasswordChar = true };
        private readonly AuthCard card;

        public LoginForm()
        {
            InitializeComponent();
            Text = "TaskMate - Login";
            StartPosition = FormStartPosition.CenterScreen;

            card = new AuthCard("TaskMate", "Log in to see your tasks", "Log in", "New here? Create an account",
                ("Email", txtEmail), ("Password", txtPassword));
            card.ShowIn(this);
            card.SubmitButton.Click += BtnLogin_Click;
            card.Link.LinkClicked += (_, _) => OpenRegister();
        }

        private void OpenRegister()
        {
            using RegisterForm registerForm = new();
            if (registerForm.ShowDialog(this) != DialogResult.OK) return;

            txtEmail.Text = registerForm.Email;
            txtPassword.Clear();
            card.ShowSuccess("Account created. You can log in now.");
            txtPassword.Focus();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            int? userId = AuthService.Login(
                txtEmail.Text.Trim(),
                txtPassword.Text
            );

            if (userId == null)
            {
                card.ShowError("Invalid email or password.");
                return;
            }

            var user = Database.Query(
                "SELECT name FROM users WHERE user_id=@id",
                Database.P("@id", userId.Value)
            );

            string userName = user.Rows[0]["name"].ToString() ?? "";

            UserSession.Login(userId.Value, userName);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
