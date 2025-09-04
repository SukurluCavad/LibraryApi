using Library_Management_SystemApi.DAL;
using Library_Management_SystemApi.DTO.AuthorDto;
using Library_Management_SystemApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Writers;
using System.Runtime.InteropServices;

namespace Library_Management_SystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthorController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetAuthors(
            [FromQuery] string?name
            )
        {
            var query= _context.Authors.AsQueryable();

            if(!string.IsNullOrWhiteSpace(name)) 
                query= query.Where(u=>u.Name.Contains(name));

            var authors= await query.Include(a=>a.Books).Select(a=>new ResultAuthorDto
            {
                Id=a.Id,
                Name=a.Name,
                Bio=a.Bio,
                Books=a.Books.Select(m=>new ResultAuthorBookDto
                {
                    Id=m.Id,
                    Title=m.Title,
                    Genre=m.Genre,
                    PublishedYear=m.PublishedYear,
                    CopiesAvailable=m.CopiesAvailable,
                }).ToList()
            }).ToListAsync();

            return Ok(authors);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetAuthor(int id)
        {

            var author= await _context.Authors.Include(a=>a.Books).FirstOrDefaultAsync(a=>a.Id==id);

            if (author is null)
                return NotFound($"{id} idli author yoxdur");

            var result = new ResultAuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Bio = author.Bio,
                Books= author.Books.Select(m=> new ResultAuthorBookDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Genre = m.Genre,
                    PublishedYear = m.PublishedYear,
                    CopiesAvailable = m.CopiesAvailable,
                }).ToList(),
            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateAuthor(CreateAuthorDto dto)
        {
            var author = new Author
            {
                Name = dto.Name,
                Bio = dto.Bio,
            };

            await _context.Authors.AddAsync(author);
            await _context.SaveChangesAsync();

            var result = new ResultAuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Bio = author.Bio,
                Books = author.Books.Select(m => new ResultAuthorBookDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Genre = m.Genre,
                    PublishedYear = m.PublishedYear,
                    CopiesAvailable = m.CopiesAvailable,
                }).ToList(),
            };

            return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateAuthor(int id,UpdateAuthorDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var author = await _context.Authors.FindAsync(id);

            if (author is null)
                return NotFound($"{id} idli author yoxdur");

            author.Name = dto.Name;
            author.Bio = dto.Bio;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author is null)
                return NotFound($"{id} idli author yoxdur");

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
