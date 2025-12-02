using BookLending.Core.common;
using BookLending.Core.DTOs;
using BookLending.Core.Entities;
using BookLending.Core.Interfaces;
using BookLending.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Infrastructure.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _context;

        public BookRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<Book> GetBooks()
            => _context.Books.Include(b => b.Category);

        public async Task<int> AddBookAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book.Id;
        }

        public async Task<ResultDto> UpdateBookAsync(UpdateBookRequest model)
        {
            var book = await _context.Books.FindAsync(model.Id);
            if (book == null)
                return ResultDto.Failure("Book not found.");
            var category = await _context.Books.FindAsync(model.CategoryId);
            if (category == null)
                return ResultDto.Failure("Category not found.");
            book.Title = model.Title;
            book.Author = model.Author;
            book.CategoryId = model.CategoryId;
            book.AvailableQuantity = model.AvailableQuantity;

            await _context.SaveChangesAsync();

            return ResultDto.SuccessResult("Book Updated successfully.");
        }
       
        public async Task<ResultDto> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return ResultDto.Failure("Book not found.");


            bool isBorrowed = await _context.UserBookBorrowings
                                            .AnyAsync(b => b.BookId == id && b.ReturnAt == null);

            if (isBorrowed)
            {

                return ResultDto.Failure("Cannot delete this book because it is currently borrowed by a user.");
            }

            
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return ResultDto.SuccessResult("Book deleted successfully.");
        }
    }
    
}
