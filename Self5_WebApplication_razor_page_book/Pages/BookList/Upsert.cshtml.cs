using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Self5_WebApplication_razor_page_book.Data;
using Self5_WebApplication_razor_page_book.Models;

namespace Self5_WebApplication_razor_page_book.Pages.BookList
{
    public class UpsertModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public UpsertModel(ApplicationDbContext context)
        {
            _context = context;
                
        }
        [BindProperty]
        public Book Book { get; set; }
        public async Task<IActionResult> OnGet(int ? id)
        {
            Book = new Book();
            if (id == null) return Page();
            Book =await _context.Books.FindAsync(id);
            return Page();
        }
        public async Task<IActionResult> OnPost()
        {
            if (Book == null) return BadRequest();
            if (!ModelState.IsValid==null) return Page();
            if (Book.Id == 0) await _context.Books.AddAsync(Book);
            else _context.Books.Update(Book);
           await _context.SaveChangesAsync();
            return RedirectToPage(nameof(Index));

        }
    }
}
