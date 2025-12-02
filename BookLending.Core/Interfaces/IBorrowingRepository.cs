using BookLending.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Core.Interfaces
{
    public interface IBorrowingRepository
    {
        IQueryable<UserBookBorrowing> GetAll();
        Task<bool> UserHasActiveBorrowAsync(Guid userId);
        Task<bool> IsBookBorrowedByUserAsync(Guid userId, int bookId);
        Task AddBorrowAsync(UserBookBorrowing borrow);
        Task<UserBookBorrowing?> GetActiveBorrowAsync(Guid userId, int bookId);
        Task<bool> ReturnBookAsync(UserBookBorrowing borrow);
    }
}
