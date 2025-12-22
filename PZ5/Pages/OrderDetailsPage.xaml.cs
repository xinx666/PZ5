using System.Linq;
using System.Windows.Controls;

namespace PZ5.Pages
{
    public partial class OrderDetailsPage : Page
    {
        private PZ5Entities _db = new PZ5Entities();
        private int _orderId;

        public OrderDetailsPage(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            LoadDetails();
        }

        private void LoadDetails()
        {
            var items = _db.OrderItems
                .Where(i => i.OrderId == _orderId)
                .Select(i => new
                {
                    ProductName = i.Products.Name,
                    PriceAtOrder = i.PriceAtOrder,
                    Quantity = i.Quantity,
                    Total = i.PriceAtOrder * i.Quantity
                })
                .ToList();

            DetailsListView.ItemsSource = items;
        }
    }
}
