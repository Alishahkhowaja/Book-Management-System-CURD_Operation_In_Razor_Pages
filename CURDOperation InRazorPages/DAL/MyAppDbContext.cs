using CURDOperation_InRazorPages.Models;
using Microsoft.EntityFrameworkCore;

namespace CURDOperation_InRazorPages.DAL
{
    public class MyAppDbContext : DbContext
    {
        public MyAppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Books> Books { get; set; }


        protected MyAppDbContext()
        {
        }
    }
}
