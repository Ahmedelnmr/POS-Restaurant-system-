using Microsoft.EntityFrameworkCore;

namespace Restaurant_POS.Models
{

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<User> Users { get; set; } 
       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var adminPassword = "12345";
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = adminPassword,
                    FullName = "المدير العام",
                    Email = "admin@restaurant.com",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            );

            // إضافة فئات افتراضية
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "مشروبات ساخنة", Description = "قهوة، شاي، وغيرها", IsActive = true },
                new Category { Id = 2, Name = "مشروبات باردة", Description = "عصائر ومياه غازية", IsActive = true },
                new Category { Id = 3, Name = "وجبات رئيسية", Description = "أطباق رئيسية", IsActive = true },
                new Category { Id = 4, Name = "مقبلات", Description = "مقبلات متنوعة", IsActive = true },
                new Category { Id = 5, Name = "حلويات", Description = "حلويات شرقية وغربية", IsActive = true }
            );

            // إضافة منتجات تجريبية
            modelBuilder.Entity<Product>().HasData(
                // مشروبات ساخنة
                new Product { Id = 1, Name = "قهوة تركية", Description = "قهوة تركية أصيلة", Price = 15.00m, CategoryId = 1, Quantity = 100, IsActive = true },
                new Product { Id = 2, Name = "شاي بالنعناع", Description = "شاي أخضر بالنعناع الطازج", Price = 10.00m, CategoryId = 1, Quantity = 100, IsActive = true },
                new Product { Id = 3, Name = "كابتشينو", Description = "كابتشينو إيطالي", Price = 25.00m, CategoryId = 1, Quantity = 100, IsActive = true },

                // مشروبات باردة
                new Product { Id = 4, Name = "عصير برتقال طازج", Description = "عصير برتقال طبيعي 100%", Price = 20.00m, CategoryId = 2, Quantity = 50, IsActive = true },
                new Product { Id = 5, Name = "عصير مانجو", Description = "عصير مانجو طبيعي", Price = 22.00m, CategoryId = 2, Quantity = 50, IsActive = true },
                new Product { Id = 6, Name = "كوكاكولا", Description = "مشروب غازي 330 مل", Price = 8.00m, CategoryId = 2, Quantity = 200, IsActive = true },

                // وجبات رئيسية
                new Product { Id = 7, Name = "كشري", Description = "كشري مصري أصلي", Price = 30.00m, CategoryId = 3, Quantity = 30, IsActive = true },
                new Product { Id = 8, Name = "فتة", Description = "فتة باللحم", Price = 50.00m, CategoryId = 3, Quantity = 20, IsActive = true },
                new Product { Id = 9, Name = "محشي", Description = "محشي ورق عنب وكوسة", Price = 45.00m, CategoryId = 3, Quantity = 25, IsActive = true },

                // مقبلات
                new Product { Id = 10, Name = "سلطة خضراء", Description = "سلطة طازجة", Price = 15.00m, CategoryId = 4, Quantity = 40, IsActive = true },
                new Product { Id = 11, Name = "بابا غنوج", Description = "بابا غنوج بالطحينة", Price = 18.00m, CategoryId = 4, Quantity = 35, IsActive = true },
                new Product { Id = 12, Name = "حمص", Description = "حمص بالطحينة", Price = 18.00m, CategoryId = 4, Quantity = 35, IsActive = true },

                // حلويات
                new Product { Id = 13, Name = "كنافة", Description = "كنافة نابلسية", Price = 35.00m, CategoryId = 5, Quantity = 20, IsActive = true },
                new Product { Id = 14, Name = "بسبوسة", Description = "بسبوسة بالقشطة", Price = 25.00m, CategoryId = 5, Quantity = 30, IsActive = true },
                new Product { Id = 15, Name = "أم علي", Description = "أم علي بالمكسرات", Price = 30.00m, CategoryId = 5, Quantity = 25, IsActive = true }
            );
        }
    }
}
