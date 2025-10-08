using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BookBuddy.Data.Entities;

namespace BookBuddy.Data.Context
{
    // Inherit from IdentityDbContext to include ASP.NET Identity tables
    public class BookBuddyDbContext : IdentityDbContext<BookBuddyUser>
    {
        public BookBuddyDbContext(DbContextOptions<BookBuddyDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        
    }
}
