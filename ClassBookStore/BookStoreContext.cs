using BookStore.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace BookStore.DAL
{
    public class BookStoreContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=BookStoreDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .Property(b => b.SalePrice)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Book>()
                .Property(b => b.CostPrice)
                .HasColumnType("decimal(10,2)");
        }
    }
}