using System.Linq;
using System.Windows.Controls;
using JuiceShopAppnew.Models;

namespace JuiceShopAppnew
{
    public partial class OrdersRecordPage : UserControl
    {
        public OrdersRecordPage()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            using (var db = new JuiceShopContext())
            {
                var orders = db.Orders
                    .Select(o => new
                    {
                        o.Id,
                        o.OrderDate,
                        o.TotalAmount,

                        // optional: show user
                        User = o.UserId
                    })
                    .OrderByDescending(o => o.Id)
                    .ToList();

                OrdersGrid.ItemsSource = orders;
            }
        }
    }
}