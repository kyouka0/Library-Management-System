using Library_Management_System.DTO;
using Library_Management_System.Rrpository.IRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBook _book;
        public BookController(IBook book)
        {
          _book = book;  
        }
        [HttpGet]
        public IActionResult GetAllBooks() 
        {
        var o = _book.GetAllBooks();
            return Ok(o);
        }
        [HttpPost]
        public IActionResult AddBook(BookDto bookDto) 
        { 
        _book.AddBook(bookDto);
            return Ok(bookDto);
        }

        [HttpPut]
        public IActionResult UpdateBook(BookDto bookDto,int id) {
        _book.Update(bookDto,id);
            return Ok(bookDto);
        
        }
        [HttpDelete]
        public IActionResult DeleteBook(int id)
        {
            _book.RemoveBook(id);
            return Ok();
        }
    }
}
