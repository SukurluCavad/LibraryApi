using Library_Management_SystemApi.DAL;
using Library_Management_SystemApi.DTO;
using Library_Management_SystemApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace Library_Management_SystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetUsers(
            [FromQuery] string? fullName,
            [FromQuery] string? email)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(fullName))
                query = query.Where(u => u.FullName.Contains(fullName));

            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(u => u.Email.Contains(email));


            var users= await query
                .Include(u=>u.BorrowRecords).Select(u=> new ResultUserDto
                {
                    Id=u.Id,
                    FullName=u.FullName,
                    Email=u.Email,
                    BorrowRecords=u.BorrowRecords.Select(m=>new ResultUserBorrowRecordDto
                    {
                        Id=m.Id,
                        BorrowDate=m.BorrowDate,
                        DueDate=m.DueDate,
                        ReturnDate=m.ReturnDate,
                        FineAmount=m.FineAmount,
                        UserId=m.UserId,
                        BookId=m.BookId,
                    }).ToList()

                }).ToListAsync();

            return Ok(users);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetUser(int id)  
        {
           var user= await _context.Users
                .Include(u=>u.BorrowRecords).FirstOrDefaultAsync(u=>u.Id==id);


            if (user is null)
                return NotFound($"{id} idli user yoxdur");


            var result = new ResultUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                BorrowRecords = user.BorrowRecords.Select(m => new ResultUserBorrowRecordDto
                {
                    Id = m.Id,
                    BorrowDate = m.BorrowDate,
                    DueDate = m.DueDate,
                    ReturnDate = m.ReturnDate,
                    FineAmount = m.FineAmount,
                    UserId = m.UserId,
                    BookId = m.BookId,
                }).ToList()
            };

            return Ok(result);

        }

        [HttpPost]

        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var result = new ResultUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                BorrowRecords = user.BorrowRecords.Select(u => new ResultUserBorrowRecordDto
                {
                    Id = u.Id,
                    BorrowDate = u.BorrowDate,
                    DueDate = u.DueDate,
                    ReturnDate = u.ReturnDate,
                    FineAmount = u.FineAmount,
                    UserId = u.UserId,
                    BookId = u.BookId,
                }).ToList()
            };

            return CreatedAtAction(nameof(GetUser), new {id=user.Id}, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateUser(int id,UpdateUserDto dto)
        {
            if(id!=dto.Id)
                return BadRequest();

            var user = await _context.Users.FindAsync(id);

            if (user is null)
                return NotFound($"{id} idli user yoxdur");


            user.FullName=dto.FullName;
            user.Email=dto.Email;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteUser(int id)
        {

            var user= await _context.Users.FindAsync(id);

            if (user is null)
                return NotFound($"{id} idli user yoxdur");

            try
            {
                _context.Users.Remove(user);

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {

                return BadRequest("Bu usere bagli borrowrecordlar vardir deye silmek mumkun deyil!");
            }
        }
    }
}
