using Microsoft.EntityFrameworkCore;
using HomeFinance.domain;

namespace HomeFinance.Infrastructure
{
    public class HomeFinanceDbContext : DbContext
    {
        public HomeFinanceDbContext(DbContextOptions<HomeFinanceDbContext> options) : base(options)
        {
        }

        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Transacao> Transacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Transacao>()
                .HasOne(t => t.Pessoa)
                .WithMany(p => p.Transacoes)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<Transacao>()
                .Property(t => t.Tipo)
                .HasConversion<string>();
        }
    }
}