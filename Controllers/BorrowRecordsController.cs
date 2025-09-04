using Library_Management_SystemApi.DAL;
using Library_Management_SystemApi.DTO.BorrowRecordDto;
using Library_Management_SystemApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_SystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowRecordsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BorrowRecordsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetBorrowRecords()
        {
            var bRecords = await _context.BorrowRecords.ToListAsync();

            return Ok(bRecords);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetBorrowRecord(int id)
        {
            var bRecord= await _context.BorrowRecords.FindAsync(id);

            if (bRecord is null)
                return NotFound($"{id} idli BorrowRecord yoxdur");

            var result = new ResultBorrowRecordDto
            {
                Id = bRecord.Id,
                BorrowDate = bRecord.BorrowDate,
                DueDate = bRecord.DueDate,
                ReturnDate = bRecord.ReturnDate,
                FineAmount = bRecord.FineAmount,
                UserId = bRecord.UserId,
                BookId = bRecord.BookId,
            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateBorrowRecord(CreateBorrowRecordDto dto)
        {

            var bRecord = new BorrowRecord
            {
                DueDate = dto.DueDate,
                UserId = dto.UserId,
                BookId = dto.BookId,
            };

            await _context.BorrowRecords.AddAsync(bRecord);
            await _context.SaveChangesAsync();

            var result = new ResultBorrowRecordDto
            {
                Id = bRecord.Id,
                BorrowDate = bRecord.BorrowDate,
                DueDate = bRecord.DueDate,
                ReturnDate = bRecord.ReturnDate,
                FineAmount = bRecord.FineAmount,
                UserId = bRecord.UserId,
                BookId = bRecord.BookId,
            };

            return CreatedAtAction(nameof(GetBorrowRecord),new {id=bRecord.Id},result);

        }


        private decimal CalculateFine(DateTime dueDate, DateTime? returnDate)
        {
            if (!returnDate.HasValue || returnDate.Value <= dueDate)
                return 0;

            var totalDaysLate = (returnDate.Value.Date - dueDate.Date).Days; 
            const decimal perDay = 2m;
            var fineAmount = totalDaysLate > 0 ? totalDaysLate * perDay : 0;
            return fineAmount;

        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateBorrowRecord(int id,UpdateBorrowRecordDto dto)
        {
            


            if(id!=dto.Id)
                return BadRequest();

            var bRecord = await _context.BorrowRecords.FindAsync(id);
            if (bRecord == null)
                return NotFound($"{id} idli BorrowRecord yoxdur");

            bRecord.DueDate = dto.DueDate;
            bRecord.ReturnDate = dto.ReturnDate;
            bRecord.FineAmount= CalculateFine(bRecord.DueDate, bRecord.ReturnDate);
            bRecord.UserId = dto.UserId;
            bRecord.BookId = dto.BookId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{id}/return")]
        public async Task<IActionResult> ReturnBorrowRecord(int id)
        {
            var bRecord = await _context.BorrowRecords.FindAsync(id);

            if (bRecord is null)
                return NotFound($"{id} id-li BorrowRecord yoxdur");

            if (bRecord.ReturnDate != null)
                return BadRequest("Bu kitab artıq qaytarılıb");

            
            bRecord.ReturnDate = DateTime.UtcNow;

           
            bRecord.FineAmount = CalculateFine(bRecord.DueDate, bRecord.ReturnDate);

            await _context.SaveChangesAsync();

            return Ok(new ResultBorrowRecordDto
            {
                Id = bRecord.Id,
                BorrowDate = bRecord.BorrowDate,
                DueDate = bRecord.DueDate,
                ReturnDate = bRecord.ReturnDate,
                FineAmount = bRecord.FineAmount,
                UserId = bRecord.UserId,
                BookId = bRecord.BookId
            });
        }


        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteBorrowRecord(int id)
        {
            var bRecord = await _context.BorrowRecords.FindAsync(id);

            if (bRecord == null)
                return NotFound($"{id} idli BorrowRecord yoxdur");

            _context.BorrowRecords.Remove(bRecord);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
