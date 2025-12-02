using BookLending.Core.Entities;
using BookLending.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Infrastructure.Repository
{
    public class BorrowingRepository : IBorrowingRepository
    {
        private readonly ApplicationDbContext _context;

        public BorrowingRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> UserHasActiveBorrowAsync(Guid userId)
        {
            return await _context.UserBookBorrowings
                .AnyAsync(x => x.UserId == userId && x.ReturnAt == null);
        }

        public async Task<bool> IsBookBorrowedByUserAsync(Guid userId, int bookId)
        {
            return await _context.UserBookBorrowings
                                 .AnyAsync(x => x.UserId == userId &&
                                                x.BookId == bookId &&
                                                x.ReturnAt == null);
        }

        public async Task AddBorrowAsync(UserBookBorrowing borrow)
        {
            _context.UserBookBorrowings.Add(borrow);
            await _context.SaveChangesAsync();
        }
        public async Task<UserBookBorrowing?> GetActiveBorrowAsync(Guid userId, int bookId)
        {
            return await _context.UserBookBorrowings
                .FirstOrDefaultAsync(x => x.UserId == userId &&
                                          x.BookId == bookId &&
                                          x.ReturnAt == null);
        }

        public async Task<bool> ReturnBookAsync(UserBookBorrowing borrow)
        {
            _context.UserBookBorrowings.Update(borrow);
            await _context.SaveChangesAsync();
            return true;
        }
        public IQueryable<UserBookBorrowing> GetAll()
        {
            return _context.UserBookBorrowings
                           .Include(b => b.Book)
                           .ThenInclude(b => b.Category);
        }

    }
}
