using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TARge25Shop.Core.Domain.Library;

namespace TARge25Shop.Data
{
    //nimetasime classi TARge25ShopContext, mis pärib DbContext klassi
    public class TARge25ShopContext : IdentityDbContext<ApplicationUser>
    {
        //tegime konteksti, mis pärib DbContext klassi
        public TARge25ShopContext(DbContextOptions<TARge25ShopContext> options) : base(options)
        {

        }
        //vaja lisada dbSet, mis on seotud meie domain klassiga Spaceship
        public DbSet<Spaceship> Spaceships { get; set; }
        public DbSet<FileToApi> FileToApis { get; set; }
        public DbSet<RealEstate> RealEstate { get; set; }
        public DbSet<FileToDatabase> FileToDatabases { get; set; }
        public DbSet<IdentityRole> ApplicationUsers { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Reader)
                .WithMany(r => r.Loans)
                .HasForeignKey(l => l.ReaderId);
        }
    }
}
