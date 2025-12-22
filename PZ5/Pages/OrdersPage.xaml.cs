using PZ5.Helpers;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;

namespace PZ5.Pages
{
    public partial class OrdersPage : Page
    {
        private PZ5Entities _db = new PZ5Entities();

        public OrdersPage()
        {
            InitializeComponent();

            if (!Session.IsAuthorized)
                return;

            LoadOrders();
        }

        private void LoadOrders()
        {
            int userId = Session.UserId.Value;

            var orders = _db.Orders
                .Where(o => o.UserId == userId)
                .Select(o => new
                {
                    o.Id,
                    o.OrderDate,
                    o.TotalAmount,
                    StatusName = o.OrderStatus.Name
                })
                .ToList();

            OrdersListView.ItemsSource = orders;
        }
        private void OrdersListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (OrdersListView.SelectedItem == null)
                return;

            dynamic selectedOrder = OrdersListView.SelectedItem;
            int orderId = selectedOrder.Id;

            NavigationService.Navigate(new OrderDetailsPage(orderId));
        }
    }
}
