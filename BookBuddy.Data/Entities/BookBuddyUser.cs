using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace BookBuddy.Data.Entities
{
    public class BookBuddyUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime JoinedDate { get; set; } = DateTime.Now;

        // Navigation property — one user can own many books
        public ICollection<Book> BooksOwned { get; set; } = new List<Book>();
    }
}
