using BookLending.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Infrastructure.BackgroundJobs
{
    public class OverdueCheckService
    {
        private readonly IBorrowingRepository _borrowRepo;

        public OverdueCheckService(IBorrowingRepository borrowRepo)
        {
            _borrowRepo = borrowRepo;
        }

        public async Task CheckOverdueBooks()
        {
            var overdue = await _borrowRepo.GetAll()
                .Where(b => b.ReturnAt == null && b.DueAt < DateTime.UtcNow)
                .ToListAsync();

            foreach (var item in overdue)
            {
                Console.WriteLine($"[Reminder] User {item.UserId} overdue on book {item.BookId}");
            }
        }
    }
}
