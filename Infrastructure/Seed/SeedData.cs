using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seed
{
    public static class SeedData
    {
        public static void Initialize(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics", ParentCategoryId = null },
                new Category { Id = 2, Name = "Computers", ParentCategoryId = 1 },
                new Category { Id = 3, Name = "Phones", ParentCategoryId = 1 },
                new Category { Id = 4, Name = "Home Appliances", ParentCategoryId = null }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Laptop X",
                    ShortDescription = "A powerful laptop",
                    Description = "16GB RAM, 512GB SSD, Intel i7",
                    SearchTerms = "laptop, computer, technology",
                    Price = 25000m
                },
                new Product
                {
                    Id = 2,
                    Name = "Smartphone Y",
                    ShortDescription = "Fast and stylish phone",
                    Description = "128GB Storage, 6GB RAM, AMOLED display",
                    SearchTerms = "phone, smartphone, technology",
                    Price = 15000m
                },
                new Product
                {
                    Id = 3,
                    Name = "Smartphone Z",
                    ShortDescription = "Powerful processor, high performance",
                    Description = "256GB Storage, 8GB RAM, 120Hz AMOLED display",
                    SearchTerms = "phone, smartphone, performance",
                    Price = 18500m
                },
                new Product
                {
                    Id = 4,
                    Name = "Tablet Pro X",
                    ShortDescription = "Ideal for entertainment and work",
                    Description = "128GB Storage, 6GB RAM, 11-inch display",
                    SearchTerms = "tablet, technology, portable",
                    Price = 12000m
                },
                new Product
                {
                    Id = 5,
                    Name = "Laptop A",
                    ShortDescription = "Lightweight and powerful",
                    Description = "512GB SSD, 16GB RAM, Intel i7 processor",
                    SearchTerms = "laptop, computer, portable",
                    Price = 28000m
                },
                new Product
                {
                    Id = 6,
                    Name = "Smartwatch S",
                    ShortDescription = "For health and fitness",
                    Description = "Heart rate monitor, GPS, water-resistant",
                    SearchTerms = "smartwatch, health, fitness",
                    Price = 4500m
                },
                new Product
                {
                    Id = 7,
                    Name = "Wireless Headphones X",
                    ShortDescription = "Clear sound, long battery life",
                    Description = "Bluetooth 5.2, Noise cancellation",
                    SearchTerms = "headphones, wireless, bluetooth",
                    Price = 2500m
                },
                new Product
                {
                    Id = 8,
                    Name = "Gaming Console V",
                    ShortDescription = "State-of-the-art gaming experience",
                    Description = "1TB SSD, 4K supported",
                    SearchTerms = "gaming console, games, entertainment",
                    Price = 19500m
                },
                new Product
                {
                    Id = 9,
                    Name = "Smart TV 55",
                    ShortDescription = "Home theater experience",
                    Description = "55-inch, 4K UHD, HDR supported",
                    SearchTerms = "television, tv, smart tv",
                    Price = 16000m
                },
                new Product
                {
                    Id = 10,
                    Name = "Wireless Speaker M",
                    ShortDescription = "Music anywhere",
                    Description = "Bluetooth, water-resistant, portable",
                    SearchTerms = "speaker, music, wireless",
                    Price = 3200m
                },
                new Product
                {
                    Id = 11,
                    Name = "Drone Air X",
                    ShortDescription = "Aerial observation and shooting",
                    Description = "4K camera, 30 min flight time",
                    SearchTerms = "drone, camera, shooting",
                    Price = 14500m
                },
                new Product
                {
                    Id = 12,
                    Name = "Camera Pro",
                    ShortDescription = "For professional photography",
                    Description = "24MP, 4K video, interchangeable lens",
                    SearchTerms = "camera, photography, shooting",
                    Price = 21000m
                }
            );

            modelBuilder.Entity<ProductCategory>().HasData(

    new ProductCategory { ProductId = 1, CategoryId = 2 }, 
    new ProductCategory { ProductId = 5, CategoryId = 2 }, 

    new ProductCategory { ProductId = 2, CategoryId = 3 }, 
    new ProductCategory { ProductId = 3, CategoryId = 3 }, 

    new ProductCategory { ProductId = 4, CategoryId = 1 }, 
    new ProductCategory { ProductId = 6, CategoryId = 1 }, 
    new ProductCategory { ProductId = 7, CategoryId = 1 }, 
    new ProductCategory { ProductId = 8, CategoryId = 1 }, 
    new ProductCategory { ProductId = 9, CategoryId = 1 }, 
    new ProductCategory { ProductId = 10, CategoryId = 1 }, 
    new ProductCategory { ProductId = 11, CategoryId = 1 }, 
    new ProductCategory { ProductId = 12, CategoryId = 1 } 
            );
        }
    }
}
