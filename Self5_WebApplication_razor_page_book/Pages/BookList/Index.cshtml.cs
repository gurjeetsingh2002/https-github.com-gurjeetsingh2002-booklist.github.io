using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Self5_WebApplication_razor_page_book.Data;
using Self5_WebApplication_razor_page_book.Models;

namespace Self5_WebApplication_razor_page_book.Pages.BookList
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel( ApplicationDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Book> Book { get; set; }
        public async Task OnGet()
        {
            Book = await _context.Books.ToListAsync();
        }
        public async Task<IActionResult> OnPostDelete(int id)
        {
            var bookInDb = await _context.Books.FindAsync(id);
            if (bookInDb == null) return NotFound();
            _context.Books.Remove(bookInDb);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
