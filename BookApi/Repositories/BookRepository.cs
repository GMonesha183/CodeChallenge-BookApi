using BookApi.Models;
using BookApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using BookApi.Data;
namespace BookApi.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Book> GetAll() => _context.Books.ToList();
        public Book GetByIsbn(string isbn)
        {
            return _context.Books.FirstOrDefault(b => b.ISBN == isbn) ?? throw new KeyNotFoundException("Book not found");
        }
        public Book Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
            return book;
        }

        public Book Update(string isbn, Book updatedBook)
        {
            var book = GetByIsbn(isbn);
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.PublicationYear = updatedBook.PublicationYear;
            _context.SaveChanges();
            return book;
        }

        public void Delete(string isbn)
        {
            var book = GetByIsbn(isbn);
            _context.Books.Remove(book);
            _context.SaveChanges();
        }
    }
}
