using System;
using System.Linq;
using System.Windows;
using JuiceShopAppnew.Models;

namespace JuiceShopAppnew
{
    public partial class ReceptionDashboard : Window
    {
        public ReceptionDashboard()
        {
            InitializeComponent();
            LoadDashboardStats();
        }

        private void LoadDashboardStats()
        {
            using (var db = new JuiceShopContext())
            {
                DateTime today = DateTime.Today;

                // 💰 TODAY SALES
                decimal todaySales = db.Orders
                    .Where(o => o.OrderDate >= today)
                    .Sum(o => (decimal?)o.TotalAmount) ?? 0;

                // 📦 ORDERS TODAY
                int ordersToday = db.Orders
                    .Count(o => o.OrderDate >= today);

                // 📉 LOW STOCK
                int lowStock = db.Products
                    .Count(p => p.Quantity <= 5);

                // 📦 TOTAL PRODUCTS
                int totalProducts = db.Products.Count();

                // 🔥 NOW PUSH TO UI (you must add x:Name in XAML)
                txtTodaySales.Text = $"Rs. {todaySales}";
                txtOrdersToday.Text = ordersToday.ToString();
                txtLowStock.Text = lowStock.ToString();
                txtTotalProducts.Text = totalProducts.ToString();
            }
        }
        // 👉 NEW ORDER (POS SYSTEM)
        private void NewOrder_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            MainContent.Children.Add(new NewOrderPage());
        }

        // 👉 CUSTOMER LIST (we'll build later)
        private void CustomerList_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            MainContent.Children.Add(new OrdersRecordPage());
        }

        // 👉 LOGOUT
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }
    }
}