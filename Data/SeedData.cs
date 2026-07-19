using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Data;

namespace DoAnChuyenNganh.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                // Kiểm tra nếu đã có dữ liệu thì dừng lại
                if (context.Rooms.Any()) return;

                // Nạp dữ liệu với hình ảnh chủ đề khách sạn từ Unsplash
                context.Rooms.AddRange(
                    new Room
                    {
                        Name = "Phòng Deluxe",
                        Price = 1200000,
                        Room_tipe = "Deluxe",
                        ImageUrl = "https://images.unsplash.com/photo-1611892440504-42a792e24d32?q=80&w=800"
                    },
                    new Room
                    {
                        Name = "Phòng Standard",
                        Price = 500000,
                        Room_tipe = "Standard",
                        ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?q=80&w=800"
                    },
                    new Room
                    {
                        Name = "Phòng Suite cao cấp",
                        Price = 2500000,
                        Room_tipe = "Suite",
                        ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?q=80&w=800"
                    },
                    new Room
                    {
                        Name = "Phòng Gia đình",
                        Price = 1800000,
                        Room_tipe = "Family",
                        ImageUrl = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?q=80&w=800"
                    }
                );
                context.SaveChanges();
            }
        }
    }
}