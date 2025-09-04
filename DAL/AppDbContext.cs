using Library_Management_SystemApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_SystemApi.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options) 
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BorrowRecord>()
                .HasOne(m=>m.User)
                .WithMany(b=>b.BorrowRecords)
                .HasForeignKey(m=>m.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        
    }
}
