using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using my_books.Controllers;
using my_books.Data;
using my_books.Data.Models;
using my_books.Data.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace my_books_tests
{
    public class BooksServiceTest
    {
        private static DbContextOptions<AppDbContext> dbContextOptions =
            new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "BookSearchDbTest")
            .Options;

        AppDbContext context;
        BooksService booksService;

        [OneTimeSetUp]
        public void Setup()
        {
            context = new AppDbContext(dbContextOptions);
            context.Database.EnsureCreated();

            SeedDatabase();

            booksService = new BooksService(context);
        }

        [Test]
        public void SearchBooksByTitle_WithMatchingTitle_Test()
        {
            var result = booksService.SearchBooksByTitle("Harry");

            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public void SearchBooksByTitle_WithPartialTitle_Test()
        {
            var result = booksService.SearchBooksByTitle("Hobbit");

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result.FirstOrDefault().Title,
                Is.EqualTo("The Hobbit"));
        }

        [Test]
        public void SearchBooksByTitle_WithoutMatchingTitle_Test()
        {
            var result = booksService.SearchBooksByTitle("Unknown");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void SearchBooksByTitle_WithEmptyTitle_Test()
        {
            var controller = new BooksController(booksService);

            var result = controller.SearchBooksByTitle("");

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [OneTimeTearDown]
        public void CleanUp()
        {
            context.Database.EnsureDeleted();
            context.Dispose();
        }

        private void SeedDatabase()
        {
            var publisher = new Publisher()
            {
                Id = 1,
                Name = "Publisher 1"
            };

            context.Publishers.Add(publisher);

            var books = new List<Book>()
            {
                new Book()
                {
                    Id = 1,
                    Title = "Harry Potter 1",
                    Description = "Book 1 Description",
                    IsRead = false,
                    Genre = "Fantasy",
                    CoverUrl = "https://...",
                    DateAdded = DateTime.Now,
                    PublisherId = 1
                },
                new Book()
                {
                    Id = 2,
                    Title = "Harry Potter 2",
                    Description = "Book 2 Description",
                    IsRead = false,
                    Genre = "Fantasy",
                    CoverUrl = "https://...",
                    DateAdded = DateTime.Now,
                    PublisherId = 1
                },
                new Book()
                {
                    Id = 3,
                    Title = "The Hobbit",
                    Description = "Book 3 Description",
                    IsRead = false,
                    Genre = "Fantasy",
                    CoverUrl = "https://...",
                    DateAdded = DateTime.Now,
                    PublisherId = 1
                }
            };

            context.Books.AddRange(books);
            context.SaveChanges();
        }
    }
}
