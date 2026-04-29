using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using JuiceShopAppnew.Models;
using JuiceShopAppnew.Helpers;

namespace JuiceShopAppnew
{
    public partial class NewOrderPage : UserControl
    {
        SqlConnection con = new SqlConnection(DBHelper.ConString);

        List<CartItem> cartItems = new List<CartItem>();
        decimal grandTotal = 0;

        public NewOrderPage()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            CategoryBox.Items.Clear();

            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT DISTINCT Category FROM Products", con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                CategoryBox.Items.Add(dr["Category"].ToString());
            }

            con.Close();

            CategoryBox.SelectionChanged += CategoryBox_SelectionChanged;
        }

        private void CategoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ProductBox.Items.Clear();

            if (CategoryBox.SelectedItem == null) return;

            string category = CategoryBox.SelectedItem.ToString();

            con.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT Name FROM Products WHERE Category = @cat", con);

            cmd.Parameters.AddWithValue("@cat", category);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ProductBox.Items.Add(dr["Name"].ToString());
            }

            con.Close();
        }

        // ADD TO CART
        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (ProductBox.SelectedItem == null)
            {
                MessageBox.Show("Select a product first!");
                return;
            }

            if (!int.TryParse(QtyBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Enter valid quantity!");
                return;
            }

            string productName = ProductBox.SelectedItem.ToString();
            decimal price = 100; // keeping your logic

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT Quantity FROM Products WHERE Name = @name", con);

            cmd.Parameters.AddWithValue("@name", productName);

            int available = (int)cmd.ExecuteScalar();

            con.Close();

            if (qty > available)
            {
                MessageBox.Show($"Only {available} items available in stock!");
                return;
            }

            CartItem item = new CartItem
            {
                Name = productName,
                Quantity = qty,
                Price = price
            };

            cartItems.Add(item);
            grandTotal += item.Total;

            CartList.Items.Add(item);

            TotalText.Text = "Total: " + grandTotal;
        }
        private void CartList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CartList.SelectedIndex == -1) return;

            var item = cartItems[CartList.SelectedIndex];

            // set quantity
            QtyBox.Text = item.Quantity.ToString();

            // 🔥 set product
            ProductBox.SelectedItem = item.Name;

            // 🔥 auto-set category based on product
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT Category FROM Products WHERE Name = @name", con);

            cmd.Parameters.AddWithValue("@name", item.Name);

            var category = cmd.ExecuteScalar()?.ToString();

            con.Close();

            if (category != null)
            {
                CategoryBox.SelectedItem = category;
            }
        }

        // UPDATE QUANTITY
        private void UpdateCart_Click(object sender, RoutedEventArgs e)
        {
            if (CartList.SelectedIndex == -1)
            {
                MessageBox.Show("Select item to update!");
                return;
            }

            if (!int.TryParse(QtyBox.Text, out int newQty) || newQty <= 0)
            {
                MessageBox.Show("Enter valid quantity!");
                return;
            }

            var item = cartItems[CartList.SelectedIndex];

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT Quantity FROM Products WHERE Name = @name", con);

            cmd.Parameters.AddWithValue("@name", item.Name);

            int available = (int)cmd.ExecuteScalar();

            con.Close();

            if (newQty > available)
            {
                MessageBox.Show($"Only {available} items available in stock!");
                return;
            }

            // adjust total
            grandTotal -= item.Total;

            item.Quantity = newQty;

            grandTotal += item.Total;

            CartList.Items.Refresh();
            TotalText.Text = "Total: " + grandTotal;

            MessageBox.Show("Cart updated successfully!");
        }

        // REMOVE
        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            if (CartList.SelectedIndex == -1)
            {
                MessageBox.Show("Select item to remove!");
                return;
            }

            var item = cartItems[CartList.SelectedIndex];

            grandTotal -= item.Total;

            cartItems.RemoveAt(CartList.SelectedIndex);
            CartList.Items.RemoveAt(CartList.SelectedIndex);

            TotalText.Text = "Total: " + grandTotal;
        }

        // GENERATE BILL (UNCHANGED)
        private void GenerateBill_Click(object sender, RoutedEventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Cart is empty!");
                return;
            }

            using (var db = new JuiceShopContext())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var order = new Order
                    {
                        OrderDate = DateTime.Now,
                        TotalAmount = grandTotal,
                        UserId = LoggedInUser.Id
                    };

                    db.Orders.Add(order);
                    db.SaveChanges();

                    foreach (var item in cartItems)
                    {
                        var product = db.Products.FirstOrDefault(p => p.Name == item.Name);

                        if (product == null)
                            throw new Exception($"Product {item.Name} not found!");

                        if (item.Quantity > product.Quantity)
                            throw new Exception($"Only {product.Quantity} {product.Name} available!");

                        var detail = new OrderDetails
                        {
                            OrderId = order.Id,
                            ProductId = product.Id,
                            Quantity = item.Quantity,
                            Price = product.Price
                        };

                        db.OrderDetails.Add(detail);
                        product.Quantity -= item.Quantity;
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    PdfBillGenerator.GenerateBill(
                        order.Id,
                        LoggedInUser.Username,
                        cartItems,
                        grandTotal
                    );

                    MessageBox.Show("Bill saved as PDF successfully!");

                    cartItems.Clear();
                    CartList.Items.Clear();
                    grandTotal = 0;
                    TotalText.Text = "Total: 0";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Order Failed: " + ex.Message);
                }
            }
        }
    }
}