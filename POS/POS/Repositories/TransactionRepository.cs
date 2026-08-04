using System.Collections.Generic;
using POS.Models;

namespace POS.Repositories
{
    public static class TransactionRepository
    {
        public static List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}