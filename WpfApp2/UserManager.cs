using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace WpfApp2
{
    public static class UserManager
    {
        private static readonly string FilePath = "users.json";

        public static List<User> Users { get; set; } = new();

        public static void Load()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var loaded = JsonSerializer.Deserialize<List<User>>(json);
                if (loaded != null) Users = loaded;
            }

            if (Users.Count == 0)
            {
                Users = new List<User>
                {
                    new Client(1, "client", "123", "Иванов Иван Иванович", "ivanov@mail.ru", 1001),
                    new Client(2, "client2", "123", "Петрова Анна Сергеевна", "petrova@mail.ru", 1002),
                    new Employee(3, "sotrudnik", "123", "Сидоров Пётр Алексеевич", "sidorov@lib.ru", "Библиотекарь", new Department(1, "Отдел художественной литературы")),
                    new Admin(4, "admin", "123", "Администратор Системы", "admin@lib.ru")
                };
            }
        }

        public static void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Users, options);
            File.WriteAllText(FilePath, json);
        }

        public static User FindUser(string login, string password)
        {
            return Users.FirstOrDefault(u => u.Authenticate(login, password));
        }

        public static bool LoginExists(string login)
        {
            return Users.Any(u => u.Login == login);
        }

        public static void ChangePassword(User user, string newPassword)
        {
            user.Password = newPassword;
            Save();
        }
    }
}