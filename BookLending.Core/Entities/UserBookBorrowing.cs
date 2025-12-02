using BookLending.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Core.Entities
{
    public class UserBookBorrowing
    {
        public int Id { get; set; }

        public Guid UserId { get; set; }

        public int BookId { get; set; }

        public DateTime BorrowAt { get; set; }
        public DateTime DueAt { get; set; }
        public DateTime? ReturnAt { get; set; }

        // Navigation
        public ApplicationUser User { get; set; }
        public Book Book { get; set; }
    }
}
