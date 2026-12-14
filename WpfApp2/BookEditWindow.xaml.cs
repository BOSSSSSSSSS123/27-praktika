using System.Windows;

namespace WpfApp2
{
    public partial class BookEditWindow : Window
    {
        private Book _book;

        public BookEditWindow(Book book = null)
        {
            InitializeComponent();
            _book = book;
            if (_book != null)
            {
                TitleBox.Text = _book.Title; AuthorBox.Text = _book.Author;
                YearBox.Text = _book.Year.ToString(); GenreBox.Text = _book.Genre;
                CountBox.Text = _book.AvailableCount.ToString();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) || string.IsNullOrWhiteSpace(AuthorBox.Text))
            {
                MessageBox.Show("Заполните хотя бы название и автора.", "Ошибка");
                return;
            }

            if (!int.TryParse(YearBox.Text, out int year) || !int.TryParse(CountBox.Text, out int count))
            {
                MessageBox.Show("Год и количество должны быть числами.", "Ошибка");
                return;
            }

            if (_book == null)
            {
                BookRepository.Add(new Book(0, TitleBox.Text, AuthorBox.Text, year, GenreBox.Text, count));
            }
            else
            {
                _book.Title = TitleBox.Text; _book.Author = AuthorBox.Text;
                _book.Year = year; _book.Genre = GenreBox.Text;
                _book.AvailableCount = count;
                BookRepository.Update(_book);
            }

            // СОХРАНЕНИЕ В ФАЙЛ
            DataManager.Save();

            DialogResult = true; Close();
        }
    }
}