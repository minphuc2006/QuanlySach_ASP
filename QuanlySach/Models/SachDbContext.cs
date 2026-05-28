using Microsoft.EntityFrameworkCore;

namespace QuanlySach.Models
{
    public class SachDbContext : DbContext
    {
        public SachDbContext(DbContextOptions<SachDbContext> options) : base(options)
        {
        }

        public DbSet<Sach> Sachs { get; set; } // Sẽ tạo thành bảng "Sachs" trong SQL
    }
}