using System.Windows;

namespace WpfApp2
{
    public partial class OrdersWindow : Window
    {
        public OrdersWindow()
        {
            InitializeComponent();
            OrdersGrid.ItemsSource = OrderManager.Orders;
        }

        private void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersGrid.SelectedItem is Order selected)
            {
                if (selected.Status == "Отменён")
                {
                    MessageBox.Show("Заказ уже отменён.", "Внимание");
                    return;
                }

                // Возвращаем книгу на полку
                var book = BookRepository.Books.FirstOrDefault(b => b.Id == selected.BookId);
                if (book != null)
                {
                    book.AvailableCount++;
                    DataManager.Save();
                }

                OrderManager.CancelOrder(selected);
                OrdersGrid.Items.Refresh();
                MessageBox.Show("Заказ отменён.", "Готово");
            }
            else
            {
                MessageBox.Show("Выберите заказ.", "Внимание");
            }
        }
    }
}