using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace A.X.I.S
{
    // Shared navigation helpers: log out of a portal and go back to the login form
    internal static class Nav
    {
        // True while a logout is closing a portal, so Login does not treat it as "the user quit the app"
        public static bool LoggingOut;

        // Re-uses the (hidden) Login form if there is one, otherwise makes a new one
        public static void ShowLogin()
        {
            Login login = null;
            foreach (Form f in Application.OpenForms)
            {
                if (f is Login) { login = (Login)f; break; }
            }
            if (login == null) login = new Login();

            login.ResetFields();
            login.Show();
            login.BringToFront();
        }

        // Asks for confirmation, closes the current portal (and any form opened from it) and shows Login again
        public static void Logout(Form current)
        {
            DialogResult answer = MessageBox.Show("Are you sure you want to log out?", "Log out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            LoggingOut = true;
            try
            {
                ShowLogin();

                // forms opened from the portal (for example the schedule) must not stay on screen
                List<Form> others = new List<Form>();
                foreach (Form f in Application.OpenForms)
                {
                    if (f != current && !(f is Login) && !(f is Welcome)) others.Add(f);
                }
                foreach (Form f in others) f.Close();

                current.Close();
            }
            finally
            {
                LoggingOut = false;
            }
        }
    }
}
