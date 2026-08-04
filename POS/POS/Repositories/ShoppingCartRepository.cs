using POS.Models;

namespace POS.Repositories
{
    public static class ShoppingCartRepository
    {
        public static ShoppingCart Cart { get; set; } = new ShoppingCart();
    }
}