using BookLending.Application.Features.Borrowing.Commands.BorrowBook;
using BookLending.Core.Entities;
using BookLending.Infrastructure.Repository;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BookLendingTests
{
    public class BorrowBookTests : TestBase
    {
       
        [Fact]
        public async Task BorrowBook_Handler_Should_Return_Failure_When_Book_Not_Found()
        {
            // arrange
            var dbFactory = new TestDbContextFactory();
            using var db = dbFactory.Context;
            var bookRepo = new BookRepository(db);
            var borrowRepo = new BorrowingRepository(db);
            var handler = new BorrowBookHandler(bookRepo, borrowRepo);

            var command = new BorrowBookCommand
            {
                UserId = Guid.NewGuid(),
                BookId = 99
            };

            // act
            var result = await handler.Handle(command, default);

            // assert
            result.Success.Should().BeFalse();
        }
        [Fact]
        public async Task BorrowBook_Should_Fail_When_User_Has_Active_Borrow()
        {
            // Arrange
            var dbFactory = new TestDbContextFactory();
            using var db = dbFactory.Context;

            var userId = Guid.NewGuid();


            var category = new BookCategory { Name = "TestCat" };
            db.BookCategories.Add(category);
            db.SaveChanges();

            var book = new Book
            {
                Title = "Test",
                Author = "Mo",
                CategoryId = category.Id,
                StartQuantity = 3,
                AvailableQuantity = 3
            };

            db.Books.Add(book);
            db.SaveChanges();

            db.UserBookBorrowings.Add(new UserBookBorrowing
            {
                UserId = userId,
                BookId = book.Id,
                BorrowAt = DateTime.UtcNow,
                DueAt = DateTime.UtcNow.AddDays(7),
                ReturnAt = null
            });

            db.SaveChanges();

            var bookRepo = new BookRepository(db);
            var borrowRepo = new BorrowingRepository(db);
            var handler = new BorrowBookHandler(bookRepo, borrowRepo);

            var command = new BorrowBookCommand
            {
                UserId = userId,
                BookId = book.Id
            };

            // Act
            var result = await handler.Handle(command, default);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("You must return your current book before borrowing a new one.");
        }
    }
}
