using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace JuiceShopAppnew
{
    public partial class LowStockPage : UserControl
    {
        public LowStockPage()
        {
            InitializeComponent();
            LoadLowStock();
        }

        private void LoadLowStock()
        {
            using (var db = new JuiceShopContext())
            {
                var lowStock = db.Products
                    .Where(p => p.Quantity < 5)
                    .ToList();

                if (lowStock.Count == 0)
                {
                    dgLowStock.Visibility = Visibility.Collapsed;
                    txtMessage.Visibility = Visibility.Visible;
                }
                else
                {
                    dgLowStock.Visibility = Visibility.Visible;
                    txtMessage.Visibility = Visibility.Collapsed;
                    dgLowStock.ItemsSource = lowStock;
                }
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadLowStock();
        }
    }
}