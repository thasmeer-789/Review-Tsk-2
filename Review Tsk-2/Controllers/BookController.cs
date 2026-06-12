using Microsoft.AspNetCore.Mvc;
namespace Review_Tsk_2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private static List<Books> library = new List<Books>()
        {
            new Books {Id = 1 , Name ="Naruto", price = 1000 },

            new Books { Id = 2 , Name = " one piece" , price = 999},


        };
        [HttpGet]
        public IActionResult GetBook()
        {
            return Ok(library);
        }

        [HttpPost]
        public IActionResult Addbook(Books book)
        {
            library.Add(book);
            return CreatedAtAction(nameof(GetBook), new {id = book.Id},book);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id , Books book)
        {
            var result = library.FirstOrDefault(n => n.Id == id);

            if(result == null)
            {
                return NotFound();
            }

            result.Name = book.Name;
            result.price = book.price;

            return Ok("Updated");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var result = library.FirstOrDefault(n => n.Id == id);

            if(result == null)
            {
                return NotFound("book not Found");
            }

            library.Remove(result);

            return Ok("Deleted");
        }
    }
}
