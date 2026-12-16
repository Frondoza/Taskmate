
using TaskMate.Utilities;

namespace TaskMate
{
    public partial class LoginForm : Form
    {
        private TextBox txtEmail = new();
        private TextBox txtPassword = new();

        public LoginForm()
        {
            InitializeComponent();

            Text = "TaskMate - Login";
            Width = 400;
            Height = 300;
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new()
            {
                Text = "TaskMate Login",
                Left = 120,
                Top = 25,
                Width = 200,
                Font = new Font("Arial", 16, FontStyle.Bold)
            };

            Label lblEmail = new()
            {
                Text = "Email:",
                Left = 50,
                Top = 85,
                Width = 80
            };

            txtEmail.SetBounds(130, 80, 200, 25);

            Label lblPassword = new()
            {
                Text = "Password:",
                Left = 50,
                Top = 125,
                Width = 80
            };

            txtPassword.SetBounds(130, 120, 200, 25);
            txtPassword.UseSystemPasswordChar = true;

            Button btnLogin = new()
            {
                Text = "Login",
                Left = 130,
                Top = 165,
                Width = 95
            };

            Button btnRegister = new()
            {
                Text = "Register",
                Left = 235,
                Top = 165,
                Width = 95
            };

            btnLogin.Click += BtnLogin_Click;

            btnRegister.Click += (sender, e) =>
            {
                using RegisterForm registerForm = new();
                registerForm.ShowDialog();
            };

            Controls.AddRange(new Control[]
            {
                lblTitle, lblEmail, txtEmail,
                lblPassword, txtPassword,
                btnLogin, btnRegister
            });
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            int? userId = AuthService.Login(
                txtEmail.Text.Trim(),
                txtPassword.Text
            );

            if (userId == null)
            {
                MessageBox.Show("Invalid email or password.");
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
