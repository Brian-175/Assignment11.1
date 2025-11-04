using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment11._1.Models;

namespace Assignment11._1.Services
{
    public interface ICRUD
    {
        void AddBook(Book book);

        List<Book> GetBooks();

        Book GetBookById(int id);

        void UpdateBook(Book book);

        void DeleteBook(Book book);
    }
}
