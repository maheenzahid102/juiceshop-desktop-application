using JuiceShopAppnew.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace JuiceShopAppnew
{
    public partial class UsersPage : UserControl
    {
        public UsersPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (var db = new JuiceShopContext())
            {
                dgUsers.ItemsSource = db.Users
                    .Where(u => u.Role == "Receptionist")
                    .ToList();
            }
        }

        // ADD
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new JuiceShopContext())
                {
                    bool exists = db.Users.Any(u => u.Username == txtUsername.Text);

                    if (exists)
                    {
                        MessageBox.Show("Username already exists!");
                        return;
                    }

                    var user = new User
                    {
                        Username = txtUsername.Text,
                        Password = txtPassword.Text,
                        Role = "Receptionist"
                    };

                    db.Users.Add(user);
                    db.SaveChanges();
                }

                MessageBox.Show("User added successfully");
                LoadUsers();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        // UPDATE
        private void Update_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgUsers.SelectedItem as User;

            if (selected == null)
            {
                MessageBox.Show("Select a user first");
                return;
            }

            // validation
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username and Password cannot be empty!");
                return;
            }

            try
            {
                using (var db = new JuiceShopContext())
                {
                    var user = db.Users.FirstOrDefault(u => u.Id == selected.Id);

                    if (user == null)
                    {
                        MessageBox.Show("User not found!");
                        return;
                    }

                    // prevent duplicate username
                    bool exists = db.Users.Any(u => u.Username == txtUsername.Text && u.Id != selected.Id);

                    if (exists)
                    {
                        MessageBox.Show("Username already exists!");
                        return;
                    }

                    // update values
                    user.Username = txtUsername.Text.Trim();
                    user.Password = txtPassword.Text.Trim();

                    db.SaveChanges();
                }

                MessageBox.Show("User updated successfully ✅");

                LoadUsers();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        // DELETE
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgUsers.SelectedItem as User;

            if (selected == null)
            {
                MessageBox.Show("Select a user first");
                return;
            }

            try
            {
                using (var db = new JuiceShopContext())
                {
                    bool hasOrders = db.Orders.Any(o => o.UserId == selected.Id);

                    if (hasOrders)
                    {
                        MessageBox.Show("Cannot delete user with existing orders!");
                        return;
                    }

                    var user = db.Users.Find(selected.Id);

                    if (user != null)
                    {
                        db.Users.Remove(user);
                        db.SaveChanges();
                    }
                }

                MessageBox.Show("User deleted successfully");
                LoadUsers();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        // AUTO-FILL WHEN SELECTING
        private void dgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selected)
            {
                txtUsername.Text = selected.Username;
                txtPassword.Text = selected.Password;
            }
        }

        private void ClearInputs()
        {
            txtUsername.Clear();
            txtPassword.Clear();
        }
    }
}