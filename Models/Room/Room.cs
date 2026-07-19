namespace DoAnChuyenNganh.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Room_tipe { get; set; }
        public string? ImageUrl { get; set; }
    }
}