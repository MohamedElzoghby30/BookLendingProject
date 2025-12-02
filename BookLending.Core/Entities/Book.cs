using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Core.Entities
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }

        public int StartQuantity { get; set; }
        public int AvailableQuantity { get; set; }

        public DateTime CreatedAt { get; set; }


        public int CategoryId { get; set; }


        public BookCategory Category { get; set; }
        public ICollection<UserBookBorrowing> Borrowings { get; set; }
    }
}
