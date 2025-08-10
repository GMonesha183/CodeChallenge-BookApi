using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using BookApi.Controllers;
using BookApi.DTOs;
using BookApi.Interfaces;
using BookApi.Models;
using System.Collections.Generic;

namespace BookApi.Tests
{
    [TestFixture]
    public class BookControllerTests
    {
        private Mock<IBookRepository> _mockRepo;
        private BookController _controller;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IBookRepository>();
            _controller = new BookController(_mockRepo.Object);
        }

        [Test]
        public void GetAllBooks_ReturnsOkWithBooks()
        {
            var books = new List<Book>
            {
                new Book { ISBN = "9780131101630", Title = "The C Programming Language", Author = "Kernighan & Ritchie", PublicationYear = 1988 },
                new Book { ISBN = "9780262033848", Title = "Alice in WonderLand", Author = "Lewis Carroll", PublicationYear = 1865 }
            };
            _mockRepo.Setup(r => r.GetAll()).Returns(books);

            var result = _controller.GetAllBooks();

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<List<Book>>(okResult.Value);
            Assert.AreEqual(2, ((List<Book>)okResult.Value).Count);
        }

        [Test]
        public void GetBookByIsbn_ReturnsOk_WhenBookFound()
        {
            var book = new Book { ISBN = "9780131101630", Title = "The C Programming Language", Author = "Kernighan & Ritchie", PublicationYear = 1988 };
            _mockRepo.Setup(r => r.GetByIsbn("9780131101630")).Returns(book);

            var result = _controller.GetBookByIsbn("9780131101630");

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(book, okResult.Value);
        }

        [Test]
        public void GetBookByIsbn_ReturnsNotFound_WhenNotExists()
        {
            _mockRepo.Setup(r => r.GetByIsbn("999")).Throws(new KeyNotFoundException());

            var result = _controller.GetBookByIsbn("999");

            Assert.IsInstanceOf<NotFoundObjectResult>(result);
        }

        [Test]
        public void AddBook_ReturnsCreatedBook()
        {
            var dto = new BookDTO
            {
                ISBN = "9781111111111",
                Title = "New Book",
                Author = "Test Author",
                PublicationYear = 2023
            };

            var book = new Book
            {
                ISBN = dto.ISBN,
                Title = dto.Title,
                Author = dto.Author,
                PublicationYear = dto.PublicationYear
            };

            _mockRepo.Setup(r => r.Add(It.IsAny<Book>())).Returns(book);

            var result = _controller.AddBook(dto);
            var createdResult = result.Result as CreatedAtActionResult;

            Assert.IsNotNull(createdResult);
            Assert.IsInstanceOf<CreatedAtActionResult>(createdResult);
            Assert.AreEqual(book, createdResult.Value);
        }


        [Test]
        public void UpdateBook_ReturnsOk_WhenSuccessful()
        {
            var dto = new BookDTO
            {
                Title = "Updated C Book",
                Author = "Kernighan",
                PublicationYear = 1990
            };

            var updatedBook = new Book
            {
                ISBN = "9780131101630",
                Title = dto.Title,
                Author = dto.Author,
                PublicationYear = dto.PublicationYear
            };

            _mockRepo.Setup(r => r.Update("9780131101630", It.IsAny<Book>())).Returns(updatedBook);

            var result = _controller.UpdateBook("9780131101630", dto);

            var okResult = result.Result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(updatedBook, okResult.Value);
        }

        [Test]
        public void UpdateBook_ReturnsNotFound_WhenNotExists()
        {
            var dto = new BookDTO
            {
                Title = "Non-existent",
                Author = "Unknown",
                PublicationYear = 2000
            };

            _mockRepo.Setup(r => r.Update("999", It.IsAny<Book>())).Throws(new KeyNotFoundException());

            var result = _controller.UpdateBook("999", dto);

            Assert.IsInstanceOf<NotFoundObjectResult>(result.Result);
        }

        [Test]
        public void DeleteBook_ReturnsNoContent_WhenSuccessful()
        {
            _mockRepo.Setup(r => r.Delete("9780262033848"));

            var result = _controller.DeleteBook("9780262033848");

            Assert.IsInstanceOf<NoContentResult>(result);
        }

        [Test]
        public void DeleteBook_ReturnsNotFound_WhenBookNotExists()
        {
            _mockRepo.Setup(r => r.Delete("999")).Throws(new KeyNotFoundException());

            var result = _controller.DeleteBook("999");

            Assert.IsInstanceOf<NotFoundObjectResult>(result);
        }
    }
}
