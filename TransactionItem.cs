using try3.Models;

namespace try3.Models
{
    public class TransactionItem
    {
        public int TransactionItemId { get; set; }

        public int TransactionId { get; set; }

        public TransactionModel Transaction { get; set; }

        public int ProductId { get; set; }

        public Product Product { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }
}