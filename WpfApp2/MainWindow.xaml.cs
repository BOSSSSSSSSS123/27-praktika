using System.Linq;
using System.Windows;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        private User _currentUser;

        public MainWindow()
        {
            InitializeComponent();
            UserManager.Load();
            OrderManager.Load();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";
            var user = UserManager.FindUser(LoginBox.Text.Trim(), PasswordBox.Password);
            if (user == null)
            {
                ErrorText.Text = "Неверный логин или пароль";
                return;
            }
            _currentUser = user;
            ShowMainPanel(user);
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var regWin = new RegisterWindow { Owner = this };
            regWin.ShowDialog();
        }

        private void ShowMainPanel(User user)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            MainPanel.Visibility = Visibility.Visible;
            WelcomeText.Text = user.GetWelcomeMessage();

            if (user is Client)
            {
                ClientBookList.Visibility = Visibility.Visible;
                EmployeeBookGrid.Visibility = Visibility.Collapsed;
                ManageBtn.Visibility = Visibility.Collapsed;
                OrdersBtn.Visibility = Visibility.Collapsed;
                ReturnBookBtn.Visibility = Visibility.Collapsed;
                OrderBookBtn.Visibility = Visibility.Visible;
            }
            else if (user is Employee || user is Admin)
            {
                EmployeeBookGrid.Visibility = Visibility.Visible;
                ClientBookList.Visibility = Visibility.Collapsed;
                ManageBtn.Visibility = Visibility.Visible;
                OrdersBtn.Visibility = Visibility.Visible;
                ReturnBookBtn.Visibility = Visibility.Visible;
                OrderBookBtn.Visibility = Visibility.Collapsed;
            }

            UpdateView();
        }

        private void UpdateView()
        {
            if (_currentUser is Client)
            {
                ClientBookList.ItemsSource = BookRepository.Books
                    .Select(b => $"{b.Title} - {b.Author} ({b.Year}) | жанр: {b.Genre} | в наличии: {b.AvailableCount}");
            }
            else
            {
                EmployeeBookGrid.ItemsSource = BookRepository.Books;
            }
            CountText.Text = $"Всего книг в каталоге: {BookRepository.Books.Count}";
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            UpdateView();
            MessageBox.Show("Список книг успешно обновлен!", "Обновление");
        }

        // Клиент заказывает книгу (-1)
        private void OrderBookBtn_Click(object sender, RoutedEventArgs e)
        {
            Book selected = null;

            // Клиент выбирает из списка ListBox (индекс)
            if (ClientBookList.SelectedIndex >= 0)
            {
                selected = BookRepository.Books[ClientBookList.SelectedIndex];
            }

            if (selected == null)
            {
                MessageBox.Show("Выберите книгу в списке.", "Внимание");
                return;
            }

            if (selected.AvailableCount <= 0)
            {
                MessageBox.Show("Экземпляров этой книги нет в наличии.", "Внимание");
                return;
            }

            selected.AvailableCount--;
            DataManager.Save();
            OrderManager.AddOrder(selected, _currentUser);
            UpdateView();
            MessageBox.Show($"Книга '{selected.Title}' заказана.", "Заказ");
        }

        // Сотрудник ставит книгу обратно (+1)
        private void ReturnBookBtn_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeBookGrid.SelectedItem is Book selected)
            {
                selected.AvailableCount++;
                DataManager.Save();
                UpdateView();
                MessageBox.Show($"Книга '{selected.Title}' возвращена на полку.", "Возврат");
            }
            else
            {
                MessageBox.Show("Выберите книгу в таблице.", "Внимание");
            }
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            var ordersWin = new OrdersWindow { Owner = this };
            ordersWin.ShowDialog();
            UpdateView();
        }

        private void ManageBtn_Click(object sender, RoutedEventArgs e)
        {
            var manageWindow = new ManageBooksWindow { Owner = this };
            manageWindow.ShowDialog();
            UpdateView();
        }

        private void ProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            var profileWin = new ProfileWindow(_currentUser) { Owner = this };
            profileWin.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            _currentUser = null;
            LoginBox.Clear();
            PasswordBox.Clear();
            ErrorText.Text = "";
            ClientBookList.ItemsSource = null;
            EmployeeBookGrid.ItemsSource = null;
            ManageBtn.Visibility = Visibility.Collapsed;
            OrdersBtn.Visibility = Visibility.Collapsed;
            OrderBookBtn.Visibility = Visibility.Collapsed;
            ReturnBookBtn.Visibility = Visibility.Collapsed;
            MainPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
    }
}