using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Core.DTOs
{
    public class BorrowingDto
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

        public Guid UserId { get; set; }

        public DateTime BorrowAt { get; set; }
        public DateTime DueAt { get; set; }
        public DateTime? ReturnAt { get; set; }

      
        public bool IsLate => ReturnAt == null && DateTime.UtcNow > DueAt;
    }
}
