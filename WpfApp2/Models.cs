using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json.Serialization;

namespace WpfApp2
{
    public enum UserRole { Client, Employee, Admin }

    public class Account
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public Account() { }
        public Account(int id, string login, string password)
        { Id = id; Login = login; Password = password; }
        public virtual bool Authenticate(string login, string password)
            => Login == login && Password == password;
    }

    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Department() { }
        public Department(int id, string name) { Id = id; Name = name; }
    }

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(Client), "Client")]
    [JsonDerivedType(typeof(Employee), "Employee")]
    [JsonDerivedType(typeof(Admin), "Admin")]
    public abstract class User : Account
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; protected set; }
        protected User() { }
        protected User(int id, string login, string password, string fullName, string email, UserRole role)
            : base(id, login, password)
        { FullName = fullName; Email = email; Role = role; }
        public abstract string GetWelcomeMessage();
    }

    public class Client : User
    {
        public int ReaderTicketNumber { get; set; }
        public Client() { }
        public Client(int id, string login, string password, string fullName, string email, int readerTicket)
            : base(id, login, password, fullName, email, UserRole.Client)
        { ReaderTicketNumber = readerTicket; }
        public override string GetWelcomeMessage()
            => $"Здравствуйте, читатель {FullName}! Ваш билет №{ReaderTicketNumber}";
    }

    public class Employee : User
    {
        public string Position { get; set; }
        public Department Department { get; set; }
        public Employee() { }
        public Employee(int id, string login, string password, string fullName, string email, string position, Department department)
            : base(id, login, password, fullName, email, UserRole.Employee)
        { Position = position; Department = department; }
        public override string GetWelcomeMessage()
            => $"Здравствуйте, сотрудник {FullName} ({Position} - {Department?.Name})";
    }

    public class Admin : User
    {
        public Admin() { }
        public Admin(int id, string login, string password, string fullName, string email)
            : base(id, login, password, fullName, email, UserRole.Admin) { }
        public override string GetWelcomeMessage()
            => $"Здравствуйте, Администратор {FullName}!";
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }
        public int AvailableCount { get; set; }

        public Book() { }
        public Book(int id, string title, string author, int year, string genre, int availableCount)
        { Id = id; Title = title; Author = author; Year = year; Genre = genre; AvailableCount = availableCount; }
    }

    public static class BookRepository
    {
        public static ObservableCollection<Book> Books { get; set; } = new();

        static BookRepository()
        {
            DataManager.Load();
            if (Books.Count == 0)
            {
                Books = new ObservableCollection<Book>
                {
                    new Book(1, "Война и мир", "Л. Н. Толстой", 1869, "Роман", 3),
                    new Book(2, "Преступление и наказание", "Ф. М. Достоевский", 1866, "Роман", 2),
                    new Book(3, "Мастер и Маргарита", "М. А. Булгаков", 1967, "Роман", 5),
                    new Book(4, "Евгений Онегин", "А. С. Пушкин", 1833, "Поэма", 4),
                    new Book(5, "Мёртвые души", "Н. В. Гоголь", 1842, "Поэма", 1),
                    new Book(6, "Отцы и дети", "И. С. Тургенев", 1862, "Роман", 2),
                };
            }
        }

        public static void Add(Book book)
        {
            book.Id = Books.Count > 0 ? Books.Max(b => b.Id) + 1 : 1;
            Books.Add(book);
        }

        public static void Update(Book book)
        {
            var existing = Books.FirstOrDefault(b => b.Id == book.Id);
            if (existing != null)
            {
                existing.Title = book.Title;
                existing.Author = book.Author;
                existing.Year = book.Year;
                existing.Genre = book.Genre;
                existing.AvailableCount = book.AvailableCount;
            }
        }
    }
}