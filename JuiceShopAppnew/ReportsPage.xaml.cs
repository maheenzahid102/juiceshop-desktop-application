using LiveCharts;
using LiveCharts.Wpf;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using JuiceShopAppnew.Models;

namespace JuiceShopAppnew
{
    public partial class ReportsPage : UserControl
    {
        public ReportsPage()
        {
            InitializeComponent();
            LoadReport();
        }

        private void LoadReport()
        {
            using (var db = new JuiceShopContext())
            {
                // 🔥 TOTAL SALES
                var total = db.Orders.Sum(o => (decimal?)o.TotalAmount) ?? 0;
                txtTotal.Text = "Total Revenue: Rs. " + total;

                // 🔥 PRODUCT SALES (MOST IMPORTANT)
                var productSales = db.OrderDetails
                    .GroupBy(od => od.Product.Name)
                    .Select(g => new
                    {
                        Product = g.Key,
                        QuantitySold = g.Sum(x => x.Quantity)
                    })
                    .OrderByDescending(x => x.QuantitySold)
                    .ToList();

                // 🔥 TOP PRODUCT
                if (productSales.Any())
                {
                    var top = productSales.First();
                    MessageBox.Show($"🔥 Most Sold Product: {top.Product} ({top.QuantitySold} sold)");
                }

                // 📊 BAR CHART (PRODUCT DEMAND)
                productChart.Series = new SeriesCollection
                {
                    new ColumnSeries
                    {
                        Title = "Demand",
                        Values = new ChartValues<int>(productSales.Select(x => x.QuantitySold))
                    }
                };

                productChart.AxisX.Clear();
                productChart.AxisX.Add(new Axis
                {
                    Labels = productSales.Select(x => x.Product).ToArray()
                });

                // 📈 LINE CHART (OPTIONAL SAME DATA)
                salesChart.Series = new SeriesCollection
                {
                    new LineSeries
                    {
                        Title = "Sales Trend",
                        Values = new ChartValues<int>(productSales.Select(x => x.QuantitySold))
                    }
                };

                // 📦 TABLE (Top Products)
                dgTopProducts.ItemsSource = productSales;

                // 🧾 ORDERS TABLE
                var orders = db.Orders
                    .Select(o => new
                    {
                        o.Id,
                        o.TotalAmount,
                        o.OrderDate
                    })
                    .OrderByDescending(o => o.Id)
                    .ToList();

                dgOrders.ItemsSource = orders;
            }
        }
        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            LoadReport();
        }
    }
}