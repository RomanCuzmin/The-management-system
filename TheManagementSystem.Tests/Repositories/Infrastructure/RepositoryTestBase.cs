using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagemmentSystem.Infrastructure;

namespace TheManagementSystem.Tests.Repositories.Infrastructure
{
    public abstract class RepositoryTestBase
    {
        protected ApplicationDbContext Context { get; }

        protected RepositoryTestBase()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            Context = new ApplicationDbContext(options);
        }

        public void Dispose()
        {
            Context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
