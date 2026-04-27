using BooksRegister.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.Internal;

namespace BooksRegister.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(Books[]), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Books[]), StatusCodes.Status404NotFound)]
        public IActionResult GetAll()
        {
            if(BooksDadosMemoria.livros.Count == 0) return NotFound();
            
            return Ok(BooksDadosMemoria.livros);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Books), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Books[]), StatusCodes.Status404NotFound)]
        public IActionResult GetById(Guid id)
        {
            var book = BooksDadosMemoria.livros.FirstOrDefault(livro => livro.id == id);
            
            if(book == null) return NotFound();
            
            return Ok(book);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Books), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(Books), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Books), StatusCodes.Status409Conflict)]
        public IActionResult Create([FromBody] BooksRquestJson book)
        {

            foreach (var titleBook in BooksDadosMemoria.livros)
            {
                if(titleBook.title.ToLower() == book.title.ToLower() && 
                   titleBook.author.ToLower() == book.author.ToLower()) 
                    return BadRequest("Livro já cadastrado com esse titulo");
            }
            
            var novoLivro = new Books()
            {
                id = Guid.NewGuid(),
                title = book.title,
                author = book.author,
                genre = book.genre,
                price = book.price,
                stock = book.stock,
                CreatAt = DateTime.UtcNow,
                UpdateAt = DateTime.UtcNow
            };
    
            BooksDadosMemoria.livros.Add(novoLivro);

            return Created(string.Empty, novoLivro);        }
        
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Books), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(Books), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Books), StatusCodes.Status409Conflict)]
        public IActionResult Update(Guid id, [FromBody] BooksRquestJson book)
        {
            
            foreach (var titleBook in BooksDadosMemoria.livros)
            {
                if(titleBook.title.ToLower() == book.title.ToLower() && 
                   titleBook.author.ToLower() == book.author.ToLower()) 
                    return BadRequest("Livro já cadastrado com esse titulo e autor");
            }
            
            var livroEncontrado = BooksDadosMemoria.livros.FirstOrDefault(livro => livro.id == id);
            
            if (livroEncontrado == null) return NotFound();
            
            livroEncontrado.title = book.title;
            livroEncontrado.author = book.author;
            livroEncontrado.genre = book.genre;
            livroEncontrado.price = book.price;
            livroEncontrado.stock = book.stock;
            livroEncontrado.UpdateAt = DateTime.UtcNow;
            
            return NoContent();
        }
        
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(Books), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Books[]), StatusCodes.Status404NotFound)]
        public IActionResult Delete(Guid id)
        {
            var book = BooksDadosMemoria.livros.FirstOrDefault(livro => livro.id == id);
            
            if (book == null) return NotFound();
            
            BooksDadosMemoria.livros.Remove(book);

            return Ok("Livro deletado com sucesso");
        }
    }
}