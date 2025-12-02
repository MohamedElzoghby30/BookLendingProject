using BookLending.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Infrastructure.Configurations
{
    public class UserBookBorrowingConfiguration : IEntityTypeConfiguration<UserBookBorrowing>
    {
        public void Configure(EntityTypeBuilder<UserBookBorrowing> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.BorrowAt)
                .IsRequired();

            builder.Property(x => x.DueAt)
                .IsRequired();

            builder.HasOne(x => x.User)
                .WithMany(u => u.Borrowings)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Book)
                .WithMany(b => b.Borrowings)
                .HasForeignKey(x => x.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
