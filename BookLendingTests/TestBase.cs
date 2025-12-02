using BookLending.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLendingTests
{
    public abstract class TestBase : IDisposable
    {
        protected readonly TestDbContextFactory Factory;
        protected ApplicationDbContext Db => Factory.Context;

        protected TestBase()
        {
            Factory = new TestDbContextFactory();
        }

        public void Dispose()
        {
            Factory.Dispose();
        }
    }
}
