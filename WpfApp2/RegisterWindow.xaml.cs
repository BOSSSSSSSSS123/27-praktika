using System.Linq;
using System.Windows;

namespace WpfApp2
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";

            if (string.IsNullOrWhiteSpace(LoginBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                ErrorText.Text = "Заполните обязательные поля";
                return;
            }

            if (UserManager.LoginExists(LoginBox.Text.Trim()))
            {
                ErrorText.Text = "Такой логин уже занят";
                return;
            }

            int newId = UserManager.Users.Count > 0
                ? UserManager.Users.Max(u => u.Id) + 1 : 1;

            User newUser;
            if (RoleBox.SelectedIndex == 0)
            {
                newUser = new Client(newId, LoginBox.Text.Trim(), PasswordBox.Password,
                    FullNameBox.Text.Trim(), EmailBox.Text.Trim(), 1000 + newId);
            }
            else
            {
                newUser = new Employee(newId, LoginBox.Text.Trim(), PasswordBox.Password,
                    FullNameBox.Text.Trim(), EmailBox.Text.Trim(), "Библиотекарь",
                    new Department(1, "Отдел"));
            }

            UserManager.Users.Add(newUser);
            UserManager.Save();

            MessageBox.Show("Регистрация успешна! Теперь вы можете войти.");
            Close();
        }
    }
}