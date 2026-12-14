using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

namespace WpfApp2
{
    public static class DataManager
    {
        private static readonly string FilePath = "books.json";

        public static void Load()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var loadedBooks = JsonSerializer.Deserialize<ObservableCollection<Book>>(json);
                if (loadedBooks != null)
                {
                    BookRepository.Books = loadedBooks;
                }
            }
        }

        public static void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(BookRepository.Books, options);
            File.WriteAllText(FilePath, json);
        }
    }
}