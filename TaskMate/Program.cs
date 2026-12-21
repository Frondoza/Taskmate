using TaskMate.Utilities;

namespace TaskMate
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            try
            {
                Database.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "TaskMate could not connect to MySQL or initialize its database.\n\n" +
                    "Check that MySQL Server is running and update the Server, User, and Password values in Utilities/Database.cs.\n\n" +
                    ex.Message,
                    "Database connection error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Logging out clears the session and returns to the login window; closing the app ends the loop.
            do
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                Application.Run(new taskMateApp());
            } while (UserSession.UserId is null);
        }
    }
}
