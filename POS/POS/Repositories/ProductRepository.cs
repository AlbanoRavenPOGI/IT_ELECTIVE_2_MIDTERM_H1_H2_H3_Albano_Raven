using System.Collections.Generic;
using POS.Models;

namespace POS.Repositories
{
    public static class ProductRepository
    {
        public static List<Product> Products { get; set; } = new List<Product>
        {
            new Product { Id = 1, Name = "Air Jordan 1 Retro High OG", Category = "Jordans", Price = 180.00m, StockQuantity = 10, ImageUrl = "/images/Air Jordan 1 Retro High OG.jpg" },
            new Product { Id = 2, Name = "Air Jordan 4 Retro 'Thunder'", Category = "Jordans", Price = 210.00m, StockQuantity = 5, ImageUrl = "/images/Air Jordan 4 Retro 'Thunder'.jpg" },
            new Product { Id = 3, Name = "Nike Kobe 8 Protro 'Halo'", Category = "Basketball", Price = 190.00m, StockQuantity = 3, ImageUrl = "/images/Nike Kobe 8 Protro 'Halo'.jpg" },
            new Product { Id = 4, Name = "Nike LeBron XXI 'Akronite'", Category = "Basketball", Price = 200.00m, StockQuantity = 0, ImageUrl = "/images/Nike LeBron XXI 'Akronite'.jpg" },
            new Product { Id = 5, Name = "Nike Air Force 1 '07", Category = "Sneakers", Price = 115.00m, StockQuantity = 15, ImageUrl = "/images/Nike Air Force 1 '07.jpg" },
            new Product { Id = 6, Name = "Nike Dunk Low 'Panda'", Category = "Sneakers", Price = 115.00m, StockQuantity = 8, ImageUrl = "/images/Nike Dunk Low 'Panda.jpg" },
            new Product { Id = 7, Name = "Nike Air Max Plus", Category = "Sneakers", Price = 175.00m, StockQuantity = 6, ImageUrl = "/images/Nike Air Max Plus.jpg" },
            new Product { Id = 8, Name = "Air Jordan 3 'White Cement'", Category = "Jordans", Price = 210.00m, StockQuantity = 4, ImageUrl = "/images/Air Jordan 3 'White Cement'.jpg" }
        };
    }
}