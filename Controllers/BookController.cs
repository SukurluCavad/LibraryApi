using Library_Management_SystemApi.DAL;
using Library_Management_SystemApi.DTO.BookDto;
using Library_Management_SystemApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_SystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetBooks(
            [FromQuery] string?title
            )
        {
            var query = _context.Books.AsQueryable();

            if(!string.IsNullOrWhiteSpace(title)) 
                query= query.Where(b=>b.Title.Contains(title));

            var book = await query.Include(b => b.BorrowRecords)
                .Select(b => new ResultBookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    PublishedYear = b.PublishedYear,
                    Genre = b.Genre,
                    CopiesAvailable = b.CopiesAvailable,
                    AuthorId = b.AuthorId,
                    BorrowRecords = b.BorrowRecords.Select(m => new ResultBookBorrowRecordDto
                    {
                        Id = m.Id,
                        BorrowDate = m.BorrowDate,
                        DueDate = m.DueDate,
                        ReturnDate = m.ReturnDate,
                        FineAmount = m.FineAmount,
                        UserId = m.UserId,

                    }).ToList()
                }).ToListAsync();

             return Ok(book);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetBook(int id)
        {
            var book= await _context.Books.Include(b=>b.BorrowRecords)
                .FirstOrDefaultAsync(b=>b.Id == id);

            if(book is null)
                return NotFound($"{id} idli book yoxdur");

            var reuslt = new ResultBookDto
            {
                Id = book.Id,
                Title = book.Title,
                PublishedYear = book.PublishedYear,
                Genre = book.Genre,
                CopiesAvailable = book.CopiesAvailable,
                AuthorId = book.AuthorId,
                BorrowRecords = book.BorrowRecords.Select(m => new ResultBookBorrowRecordDto
                {
                    Id = m.Id,
                    BorrowDate = m.BorrowDate,
                    DueDate = m.DueDate,
                    ReturnDate = m.ReturnDate,
                    FineAmount = m.FineAmount,
                    UserId = m.UserId,
                }).ToList()
            };

            return Ok(reuslt);
        }

        [HttpPost]

        public async Task<IActionResult> CreateBoook(CreateBookDto dto)
        {

            var book = new Book
            {
                Title = dto.Title,
                PublishedYear = dto.PublishedYear,
                Genre = dto.Genre,
                CopiesAvailable = dto.CopiesAvailable,
                AuthorId = dto.AuthorId,
            };

            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();

            var result = new ResultBookDto
            {
                Id = book.Id,
                Title = book.Title,
                PublishedYear = book.PublishedYear,
                Genre = book.Genre,
                CopiesAvailable = book.CopiesAvailable,
                AuthorId = book.AuthorId,
                BorrowRecords = book.BorrowRecords.Select(m => new ResultBookBorrowRecordDto
                {
                    Id = m.Id,
                    BorrowDate = m.BorrowDate,
                    DueDate = m.DueDate,
                    ReturnDate = m.ReturnDate,
                    FineAmount = m.FineAmount,
                    UserId = m.UserId,
                }).ToList()
            };

            return CreatedAtAction(nameof(GetBook),new { id=book.Id },result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateBook(int id,UpdateBookDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var book = await _context.Books.FindAsync(id);

            if (book is null)
                return NotFound($"{id} idli book yoxdur");

            book.Title = dto.Title;
            book.PublishedYear = dto.PublishedYear;
            book.Genre = dto.Genre;
            book.CopiesAvailable = dto.CopiesAvailable;
            book.AuthorId= dto.AuthorId;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await  _context.Books.FindAsync(id);

            if (book is null)
                return NotFound($"{id} idli book yoxdur");

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

}
