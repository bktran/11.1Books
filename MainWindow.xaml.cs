using _11._1Books.Models;
using _11._1Books.Services;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _11._1Books
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ICRUD crud;
        Book newBook = new Book();
        Book? selectedBook = null;
        public MainWindow(ICRUD _crud)
        {
            InitializeComponent();
            this.crud = _crud;
            BookGrid.ItemsSource = crud.GetBooks();
            AddBookGrid.DataContext = newBook;
        }
        private void AddBook(object sender, RoutedEventArgs e)
        {
            crud.AddBook(newBook);
            MessageBox.Show("Book added successfully!");
            BookGrid.ItemsSource = crud.GetBooks();
            newBook = new Book();
            AddBookGrid.DataContext = newBook;
        }
        private void UpdateBookforEdit(object sender, RoutedEventArgs e)
        {
            selectedBook = (sender as FrameworkElement)?.DataContext as Book;
            UpdateBookGrid.DataContext = selectedBook;
        }
        private void DeleteBook(object sender, RoutedEventArgs e)
        {
            var book = (sender as FrameworkElement)?.DataContext as Book;
            crud.DeleteBook(book);
            MessageBox.Show($"Deleted {book.Title}");
            BookGrid.ItemsSource = crud.GetBooks();
        }
        private void UpdateBook(object sender, RoutedEventArgs e)
        {
            crud.UpdateBook(selectedBook);
            MessageBox.Show("Book updated!");
            BookGrid.ItemsSource= crud.GetBooks();

        }

    }
}
    