using Microsoft.EntityFrameworkCore;
using try3.Models;

namespace try3.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        public DbSet<TransactionModel> Transactions { get; set; }

        public DbSet<TransactionItem> TransactionItems { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=localhost;database=SM_TPS;user=root;password=Ansi2505@;",
                ServerVersion.AutoDetect(
                    "server=localhost;database=SM_TPS;user=root;password=Ansi2505@;"));
        }
    }
}