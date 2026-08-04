using System.Linq;
using Microsoft.AspNetCore.Mvc;
using POS.DTOs;
using POS.Models;
using POS.Repositories;

namespace POS.Controllers
{
    public class CheckoutController : Controller
    {
        public IActionResult Index()
        {
            if (!ShoppingCartRepository.Cart.Items.Any())
            {
                TempData["Error"] = "Your cart is empty. Add items before checking out.";
                return RedirectToAction("Index", "Product");
            }

            return View(new CheckoutFormDTO());
        }

        [HttpPost]
        public IActionResult Process(CheckoutFormDTO dto)
        {
            if (!ShoppingCartRepository.Cart.Items.Any())
            {
                ModelState.AddModelError("", "Cannot process checkout with an empty cart.");
                return View("Index", dto);
            }

            if (!ModelState.IsValid)
            {
                return View("Index", dto);
            }

            var transaction = new Transaction
            {
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                TotalAmount = ShoppingCartRepository.Cart.GrandTotal,
                PurchasedItems = ShoppingCartRepository.Cart.Items.ToList()
            };

            foreach (var item in ShoppingCartRepository.Cart.Items)
            {
                var product = ProductRepository.Products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    product.StockQuantity -= item.Quantity;
                }
            }

            TransactionRepository.Transactions.Add(transaction);

            ShoppingCartRepository.Cart.Items.Clear();

            return RedirectToAction("Confirmation", new { id = transaction.TransactionId });
        }

        public IActionResult Confirmation(System.Guid id)
        {
            var transaction = TransactionRepository.Transactions.FirstOrDefault(t => t.TransactionId == id);
            if (transaction == null) return RedirectToAction("Index", "Product");

            return View(transaction);
        }

        public IActionResult History()
        {
            return View(TransactionRepository.Transactions);
        }
    }
}