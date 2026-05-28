using Microsoft.EntityFrameworkCore; // Phải có dòng này
using Web_Sach.Models; // Phải có dòng này

namespace Web_Sach.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Book> Books { get; set; }
    }
}