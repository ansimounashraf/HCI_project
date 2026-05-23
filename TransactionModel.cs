using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using try3.Model;

namespace try3.Models
{
    public class TransactionModel
    {
        [Key]
        public int TransactionId { get; set; }

        public DateTime Date { get; set; }

        public decimal Subtotal { get; set; }

        public decimal VAT { get; set; }

        public decimal FinalTotal { get; set; }

        public ICollection<TransactionItem> Items
        {
            get;
            set;
        } = new List<TransactionItem>();
    }
}