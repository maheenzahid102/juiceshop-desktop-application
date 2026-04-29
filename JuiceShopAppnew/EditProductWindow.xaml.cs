using JuiceShopAppnew.Models;
using System.Windows;

namespace JuiceShopAppnew
{
    public partial class EditProductWindow : Window
    {
        Product product;

        public EditProductWindow(Product p)
        {
            InitializeComponent();

            product = p;

            txtName.Text = p.Name;
            txtCategory.Text = p.Category;
            txtPrice.Text = p.Price.ToString();
            txtQuantity.Text = p.Quantity.ToString();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new JuiceShopContext())
            {
                var item = db.Products.Find(product.Id);

                if (item == null)
                {
                    MessageBox.Show("Product not found!");
                    return;
                }

                item.Name = txtName.Text;
                item.Category = txtCategory.Text;
                item.Price = decimal.Parse(txtPrice.Text);
                item.Quantity = int.Parse(txtQuantity.Text);

                db.SaveChanges();
            }

            MessageBox.Show("Updated!");
            this.Close();
        }
    }
}