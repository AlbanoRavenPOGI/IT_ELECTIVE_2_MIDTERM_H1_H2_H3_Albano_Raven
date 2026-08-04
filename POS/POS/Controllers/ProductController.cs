using System.Linq;
using Microsoft.AspNetCore.Mvc;
using POS.DTOs;
using POS.Repositories;

namespace POS.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = ProductRepository.Products;
            return View("~/Views/Products/Index.cshtml", products);
        }

        [HttpPost]
        public IActionResult AddToCart(AddToCartDTO dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid quantity provided.";
                return RedirectToAction("Index");
            }

            var product = ProductRepository.Products.FirstOrDefault(p => p.Id == dto.ProductId);
            if (product == null) return NotFound();

            var existingCartItem = ShoppingCartRepository.Cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
            int currentCartQty = existingCartItem?.Quantity ?? 0;

            if (currentCartQty + dto.Quantity > product.StockQuantity)
            {
                TempData["Error"] = $"Cannot add item. Only {product.StockQuantity - currentCartQty} additional pair(s) available in stock.";
                return RedirectToAction("Index");
            }

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += dto.Quantity;
            }
            else
            {
                ShoppingCartRepository.Cart.Items.Add(new Models.CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = dto.Quantity
                });
            }

            TempData["Success"] = $"{product.Name} added to cart!";
            return RedirectToAction("Index");
        }
    }
}