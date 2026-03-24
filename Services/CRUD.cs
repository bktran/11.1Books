using _11._1Books.Data;
using _11._1Books.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._1Books.Services
{
    internal class CRUD : ICRUD
    {
        private BookContext _bookContext;
        public CRUD(BookContext bookContext)
        {
            _bookContext = bookContext;
        }
        public void AddBook(Book book)
        {
            _bookContext.Books.Add(book);
            _bookContext.SaveChanges();
        }

        public void DeleteBook(Book book)
        {
            _bookContext.Books.Remove(book);
            _bookContext.SaveChanges();
        }

        public Book GetBookByISBN(int isbn)
        {
            return _bookContext.Books.Find(isbn);
        }

        public List<Book> GetBooks()
        {
            return _bookContext.Books.ToList();
        }

        public void UpdateBook(Book book)
        {
            _bookContext.Books.Update(book);
            _bookContext.SaveChanges();
        }
    }
}
