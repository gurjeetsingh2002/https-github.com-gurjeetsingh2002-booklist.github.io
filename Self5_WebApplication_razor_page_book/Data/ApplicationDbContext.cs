using Microsoft.EntityFrameworkCore;
using Self5_WebApplication_razor_page_book.Models;

namespace Self5_WebApplication_razor_page_book.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
                
        }
        public DbSet<Book> Books { get; set; }
    }
}
