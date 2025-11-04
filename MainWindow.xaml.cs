using Assignment11._1.Services;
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
using Assignment11._1.Models;


namespace Assignment11._1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ICRUD crud;
        Book newBook = new Book();
        Book selectedBook = null;
        public MainWindow(ICRUD _crud)
        {
            InitializeComponent();
            this.crud = _crud;
            BookGrid.ItemsSource = crud.GetBooks();
            AddBookGrid.DataContext = newBook;
        }

        private void UpdateBookforEdit(object sender, RoutedEventArgs e)
        {
            selectedBook = (sender as FrameworkElement)?.DataContext as Book;
            UpdateBookGrid.DataContext = selectedBook;

        }
        private void DeleteBook(object sender, RoutedEventArgs e)
        {
            var book = (sender as FrameworkElement).DataContext as Book;
            crud.DeleteBook(book);
            BookGrid.ItemsSource = crud.GetBooks();
        }
        private void AddBook(object sender, RoutedEventArgs e)
        {
            crud.AddBook(newBook);
            BookGrid.ItemsSource = crud.GetBooks();
            newBook = new Book();
            AddBookGrid.DataContext = newBook;

        }

        private void UpdateBook(object sender, RoutedEventArgs e)
        {
            crud.UpdateBook(selectedBook);
            BookGrid.ItemsSource = crud.GetBooks();
        }
    }
}