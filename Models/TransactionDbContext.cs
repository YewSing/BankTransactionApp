using Microsoft.EntityFrameworkCore;

namespace BankTransactions.Models
{
    public class TransactionDbContext:DbContext
    {
        public TransactionDbContext(DbContextOptions<TransactionDbContext> options ): base(options)
        {
            
        }

        // after creating physcial database, the corresponding table
        // for Transaction model is named "Transactions"
        public DbSet<Transaction> Transactions { get; set; }    
    }
}
