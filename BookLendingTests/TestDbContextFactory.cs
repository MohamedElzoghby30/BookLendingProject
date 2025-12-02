using BookLending.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLendingTests
{
   
        public class TestDbContextFactory : IDisposable
        {
            public ApplicationDbContext Context { get; }

            public TestDbContextFactory()
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options;

                Context = new ApplicationDbContext(options);
            }

            public void Dispose()
            {
                Context.Database.EnsureDeleted();
                Context.Dispose();
            }
        }
}
