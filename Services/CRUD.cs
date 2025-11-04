using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment11._1.Models;
using Assignment11._1.Data;

namespace Assignment11._1.Services
{
    class CRUD : ICRUD
    {
        private BookContext context;

        public CRUD(BookContext _context)
        {
            context = _context;
        }
        public void AddBook(Book book)
        {
            context.Books.Add(book);
            context.SaveChanges();
        }

        public void DeleteBook(Book book)
        {
            context.Books.Remove(book);
            context.SaveChanges();
        }

        public Book GetBookById(int id)
        {
            return context.Books.Find(id);
        }

        public List<Book> GetBooks()
        {
            return context.Books.ToList();
        }

        public void UpdateBook(Book book)
        {
            context.Books.Update(book);
            context.SaveChanges();
        }
    }
}
