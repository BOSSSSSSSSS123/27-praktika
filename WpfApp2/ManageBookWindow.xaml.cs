using System.Windows;

namespace WpfApp2
{
    public partial class ManageBooksWindow : Window
    {
        public ManageBooksWindow()
        {
            InitializeComponent();
            BooksGrid.ItemsSource = BookRepository.Books;
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var editWin = new BookEditWindow(null);
            editWin.Owner = this;
            if (editWin.ShowDialog() == true) BooksGrid.Items.Refresh();
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Book selectedBook)
            {
                var editWin = new BookEditWindow(selectedBook);
                editWin.Owner = this;
                if (editWin.ShowDialog() == true) BooksGrid.Items.Refresh();
            }
            else MessageBox.Show("Выберите книгу для редактирования.", "Внимание");
        }
    }
}