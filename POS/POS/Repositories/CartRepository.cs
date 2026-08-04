using POS.Models;

namespace POS.Repositories
{
    public static class CartRepository
    {
        public static ShoppingCart ActiveCart { get; set; } = new();
    }
}
