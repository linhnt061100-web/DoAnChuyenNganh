using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Models; // Đảm bảo dòng này trỏ đúng tới namespace chứa class Room của bạn

namespace DoAnChuyenNganh.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; }
    }
}