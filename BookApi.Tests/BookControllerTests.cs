using NUnit.Framework;
using Moq;
using BookApi.Controllers;
using BookApi.Interfaces;
using BookApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookApi.Tests
{
    public class BookControllerTests
    {
        private BookController _controller;
        private Mock<IBookRepository> _mockRepo;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IBookRepository>();
            _controller = new BookController(_mockRepo.Object);
        }

        [Test]
        public void GetAll_ReturnsListOfBooks()
        {
            // Arrange
            var books = new List<Book>
            {
                new Book { ISBN = "123", Title = "Test Book", Author = "Tester", PublicationYear = 2023 }
            };
            _mockRepo.Setup(repo => repo.GetAll()).Returns(books);

            // Act
            var result = _controller.GetAll();

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            var bookList = okResult.Value as List<Book>;
            Assert.AreEqual(1, bookList.Count);
        }

        [Test]
        public void GetByIsbn_ReturnsNotFound_WhenBookNotFound()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetByIsbn("999")).Returns((Book)null);

            // Act
            var result = _controller.GetByIsbn("999");

            // Assert
            Assert.IsInstanceOf<NotFoundResult>(result);
        }

        [Test]
        public void AddBook_ReturnsCreatedAtActionResult()
        {
            // Arrange
            var newBook = new Book
            {
                ISBN = "456",
                Title = "New Book",
                Author = "Someone",
                PublicationYear = 2025
            };
            _mockRepo.Setup(repo => repo.Add(newBook)).Returns(newBook);

            // Act
            var result = _controller.AddBook(newBook);

            // Assert
            Assert.IsInstanceOf<CreatedAtActionResult>(result);
        }
    }
}
