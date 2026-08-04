using Microsoft.AspNetCore.Mvc;
using POS.DTOs;
using POS.Repositories;
using System.Linq;

namespace POS.Controllers
{
    public class CartController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(ShoppingCartRepository.Cart);
        }

        [HttpPost]
        public IActionResult UpdateQuantity(UpdateCartDTO dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please provide a valid quantity.";
                return RedirectToAction("Index");
            }

            if (dto.Quantity == 0)
            {
                return Remove(dto.ProductId);
            }

            var product = ProductRepository.Products.FirstOrDefault(p => p.Id == dto.ProductId);
            if (product == null)
            {
                TempData["Error"] = "Selected product was not found.";
                return RedirectToAction("Index");
            }

            if (dto.Quantity > product.StockQuantity)
            {
                TempData["Error"] = $"Cannot set quantity to {dto.Quantity}. Only {product.StockQuantity} available in stock.";
                return RedirectToAction("Index");
            }

            var cartItem = ShoppingCartRepository.Cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
            if (cartItem != null)
            {
                cartItem.Quantity = dto.Quantity;
                TempData["Success"] = $"Updated quantity for {cartItem.ProductName}.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var item = ShoppingCartRepository.Cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                ShoppingCartRepository.Cart.Items.Remove(item);
                TempData["Success"] = $"{item.ProductName} removed from cart.";
            }

            return RedirectToAction("Index");
        }
    }
}