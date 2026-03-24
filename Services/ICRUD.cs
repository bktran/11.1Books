using _11._1Books.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._1Books.Services
{
    public  interface ICRUD
    {
        void AddBook(Book book);
        List<Book> GetBooks();
        Book GetBookByISBN(int isbn);
        void UpdateBook(Book book);
        void DeleteBook(Book book); 
    }
}
