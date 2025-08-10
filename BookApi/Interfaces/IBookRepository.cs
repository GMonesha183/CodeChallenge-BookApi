using BookApi.Models;
using System.Collections.Generic;

namespace BookApi.Interfaces
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();
        Book GetByIsbn(string isbn);
        Book Add(Book book);
        Book Update(string isbn, Book book);
        void Delete(string isbn);
    }
}
