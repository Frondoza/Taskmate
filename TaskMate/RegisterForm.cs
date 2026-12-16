
using TaskMate.Utilities;

namespace TaskMate
{
    public partial class RegisterForm : Form
    {
        private TextBox txtName = new();
        private TextBox txtEmail = new();
        private TextBox txtPassword = new();
        private TextBox txtConfirmPassword = new();

        public RegisterForm()
        {
            InitializeComponent();

            Text = "TaskMate - Register";
            Width = 420;
            Height = 370;
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new()
            {
                Text = "Create Account",
                Left = 120,
                Top = 20,
                Width = 220,
                Font = new Font("Arial", 16, FontStyle.Bold)
            };

            AddField("Name:", txtName, 75);
            AddField("Email:", txtEmail, 125);

            AddField("Password:", txtPassword, 175);
            txtPassword.UseSystemPasswordChar = true;

            AddField("Confirm Password:", txtConfirmPassword, 225);
            txtConfirmPassword.UseSystemPasswordChar = true;

            Button btnRegister = new()
            {
                Text = "Register",
                Left = 140,
                Top = 275,
                Width = 120
            };

            btnRegister.Click += BtnRegister_Click;

            Controls.Add(title);
            Controls.Add(btnRegister);
        }

        private void AddField(string labelText, TextBox textBox, int top)
        {
            Label label = new()
            {
                Text = labelText,
                Left = 35,
                Top = top,
                Width = 120
            };

            textBox.SetBounds(160, top - 5, 200, 25);

            Controls.Add(label);
            Controls.Add(textBox);
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            bool registered = AuthService.Register(
                txtName.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPassword.Text
            );

            if (!registered)
            {
                MessageBox.Show("This email is already registered.");
                return;
            }

            MessageBox.Show("Account created successfully!");
            Close();
        }
    }
}
