using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace WpfApp2
{
    public class Order
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public string UserLogin { get; set; }
        public string Status { get; set; } = "Активен";
    }

    public static class OrderManager
    {
        private static readonly string FilePath = "orders.json";

        public static List<Order> Orders { get; set; } = new();

        public static void Load()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var loaded = JsonSerializer.Deserialize<List<Order>>(json);
                if (loaded != null) Orders = loaded;
            }
        }

        public static void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Orders, options);
            File.WriteAllText(FilePath, json);
        }

        public static void AddOrder(Book book, User user)
        {
            int newId = Orders.Count > 0 ? Orders.Max(o => o.Id) + 1 : 1;
            Orders.Add(new Order
            {
                Id = newId,
                BookId = book.Id,
                BookTitle = book.Title,
                UserLogin = user.Login,
                Status = "Активен"
            });
            Save();
        }

        public static void CancelOrder(Order order)
        {
            order.Status = "Отменён";
            Save();
        }

        public static void RemoveOrder(Order order)
        {
            var book = BookRepository.Books.FirstOrDefault(b => b.Id == order.BookId);
            if (book != null && order.Status == "Активен")
            {
                book.AvailableCount++;
                DataManager.Save();
            }
            Orders.Remove(order);
            Save();
        }
    }
}