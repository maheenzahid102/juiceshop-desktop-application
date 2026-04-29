using JuiceShopAppnew.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace JuiceShopAppnew
{
    public partial class AddProductPage : UserControl
    {
        public AddProductPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            using (var db = new JuiceShopContext())
            {
                dgProducts.ItemsSource = db.Products.ToList();
            }
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new JuiceShopContext())
            {
                var product = new Product
                {
                    Name = txtName.Text,
                    Category = txtCategory.Text,
                    Price = decimal.Parse(txtPrice.Text),
                    Quantity = int.Parse(txtQuantity.Text)
                };

                db.Products.Add(product);
                db.SaveChanges();
            }

            LoadProducts();

            // Clear inputs
            txtName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var product = dgProducts.SelectedItem as Product;

            if (product == null)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            using (var db = new JuiceShopContext())
            {
                var item = db.Products.Find(product.Id);
                db.Products.Remove(item);
                db.SaveChanges();
            }

            LoadProducts();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            using (var db = new JuiceShopContext())
            {
                dgProducts.ItemsSource = db.Products
                    .Where(p => p.Name.StartsWith(txtSearch.Text))
                    .ToList();
            }
        }
    }
}