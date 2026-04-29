using System;
using System.Linq;
using System.Windows;
using JuiceShopAppnew.Helpers;
using JuiceShopAppnew.Models;

namespace JuiceShopAppnew
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password.Trim();

            txtError.Visibility = Visibility.Collapsed;

            // 1️⃣ VALIDATION
            if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(password))
            {
                ShowError("Please enter username and password");
                return;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Username is required");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Password is required");
                return;
            }

            using (var db = new JuiceShopContext())
            {
                // 2️⃣ GET USER
                var user = db.Users.FirstOrDefault(u => u.Username == username);

                if (user == null)
                {
                    ShowError("Username is incorrect");
                    return;
                }

                if (user.Password != password)
                {
                    ShowError("Password is incorrect");
                    return;
                }

                // 3️⃣ STORE SESSION USER (IMPORTANT FIX)
                LoggedInUser.Id = user.Id;
                LoggedInUser.Username = user.Username;
                LoggedInUser.Role = user.Role;

                // 4️⃣ REDIRECT BASED ON ROLE
                if (user.Role == "Admin")
                {
                    new AdminDashboard().Show();
                }
                else if (user.Role == "Receptionist")
                {
                    new ReceptionDashboard().Show();
                }
                else
                {
                    ShowError("Invalid user role");
                    return;
                }

                this.Close();
            }
        }

        // 🔥 CLEAN ERROR HANDLER
        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
        }
    }
}