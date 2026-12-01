using FashionEyewearStore.Models;
using Microsoft.EntityFrameworkCore;

namespace FashionEyewearStore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<EyewearProduct> EyewearProducts => Set<EyewearProduct>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EyewearProduct>().HasData(
                new EyewearProduct
                {
                    Id = 1,
                    Name = "Aether Aviator Gold",
                    Category = "Kính râm",
                    FrameShape = "Aviator",
                    Price = 1450000m,
                    Stock = 15,
                    ImageUrl = "https://images.unsplash.com/photo-1572635196237-14b3f281503f?w=600",
                    Description = "Gọng hợp kim nhẹ mạ vàng, tròng phân cực UV400 chống chói hiệu quả."
                },
                new EyewearProduct
                {
                    Id = 2,
                    Name = "Solis Acetate Square",
                    Category = "Gọng cận",
                    FrameShape = "Vuông",
                    Price = 1180000m,
                    Stock = 20,
                    ImageUrl = "https://images.unsplash.com/photo-1511499767150-a48a237f0083?w=600",
                    Description = "Nhựa Acetate cao cấp bóng mịn, dáng vuông hiện đại phù hợp cắt tròng cận/loạn."
                },
                new EyewearProduct
                {
                    Id = 3,
                    Name = "Lumina Blue-Cut Oval",
                    Category = "Kính chống ánh sáng xanh",
                    FrameShape = "Oval",
                    Price = 950000m,
                    Stock = 25,
                    ImageUrl = "https://images.unsplash.com/photo-1591076482161-42ce6469f63f?w=600",
                    Description = "Lọc ánh sáng xanh từ màn hình máy tính, giảm mỏi mắt khi làm việc dài giờ."
                },
                new EyewearProduct
                {
                    Id = 4,
                    Name = "Vesper Cat-Eye Noir",
                    Category = "Kính râm",
                    FrameShape = "Mắt mèo",
                    Price = 1620000m,
                    Stock = 12,
                    ImageUrl = "https://images.unsplash.com/photo-1508296695146-257a814070b4?w=600",
                    Description = "Thiết kế mắt mèo cá tính, bản lề 5 chấu chắc chắn, tôn đường nét gương mặt."
                }
            );
        }
    }
}
