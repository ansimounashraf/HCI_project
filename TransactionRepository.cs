using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using try3.Data;
using try3.Models;

namespace try3.Repositories
{
    public class TransactionRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public ObservableCollection<Transaction> GetAll()
        {
            return new ObservableCollection<Transaction>(
                _context.Transactions
                .Include(t => t.Items)
                .ToList());
        }

        public void Add(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
        }
    }
}