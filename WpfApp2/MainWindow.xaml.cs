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
            UserManager.Load(); // Загрузка пользователей из файла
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
            var regWin = new RegisterWindow();
            regWin.Owner = this;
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
            }
            else if (user is Employee || user is Admin)
            {
                EmployeeBookGrid.Visibility = Visibility.Visible;
                ClientBookList.Visibility = Visibility.Collapsed;
                ManageBtn.Visibility = Visibility.Visible;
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

        private void ManageBtn_Click(object sender, RoutedEventArgs e)
        {
            var manageWindow = new ManageBooksWindow();
            manageWindow.Owner = this;
            manageWindow.ShowDialog();
            UpdateView();
        }

        private void ProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            var profileWin = new ProfileWindow(_currentUser);
            profileWin.Owner = this;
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
            MainPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
    }
}