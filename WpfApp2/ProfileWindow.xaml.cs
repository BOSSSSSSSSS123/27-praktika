using System.Windows;

namespace WpfApp2
{
    public partial class ProfileWindow : Window
    {
        private User _user;

        public ProfileWindow(User user)
        {
            InitializeComponent();
            _user = user;
            InfoText.Text = $"Пользователь: {_user.FullName}\nЛогин: {_user.Login}";
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";

            if (string.IsNullOrWhiteSpace(NewPasswordBox.Password))
            {
                ErrorText.Text = "Введите новый пароль";
                return;
            }

            if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
            {
                ErrorText.Text = "Пароли не совпадают";
                return;
            }

            UserManager.ChangePassword(_user, NewPasswordBox.Password);
            MessageBox.Show("Пароль успешно изменен!");
            Close();
        }
    }
}