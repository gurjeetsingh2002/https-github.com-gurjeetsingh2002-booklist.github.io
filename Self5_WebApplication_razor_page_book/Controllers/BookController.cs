using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Self5_WebApplication_razor_page_book.Data;

namespace Self5_WebApplication_razor_page_book.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BookController(ApplicationDbContext context)
        {
            _context = context;
        }
   
    [HttpGet]
    public IActionResult GetAll()
        {
            return Json(new { data = _context.Books.ToList() });
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var bookInDb = _context.Books.Find(id);
            if (bookInDb == null) return Json(new { success=false, message="Something Went Wrong While Delete Data!!" });
            _context.Books.Remove(bookInDb);
            _context.SaveChanges();
            return Json(new { success=true, message="Data Deleted Successfully" });
        }
    }

}
