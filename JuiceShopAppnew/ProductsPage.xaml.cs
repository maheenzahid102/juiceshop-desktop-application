using JuiceShopAppnew.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace JuiceShopAppnew
{
    public partial class ProductsPage : UserControl
    {
        public ProductsPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        Product selectedProduct;

        private void LoadProducts()
        {
            using (var db = new JuiceShopContext())
            {
                dgProducts.ItemsSource = db.Products.ToList();
            }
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

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            selectedProduct = dgProducts.SelectedItem as Product;

            if (selectedProduct == null)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            EditProductWindow edit = new EditProductWindow(selectedProduct);
            edit.ShowDialog();

            LoadProducts();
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
    }
}