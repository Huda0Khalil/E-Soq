using Microsoft.EntityFrameworkCore;
using ProductService.Data.Entities;

namespace ProductService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
       public DbSet<Category> Categories { get; set; }
        public DbSet<Image> Images { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Product>()
            .Property(p => p.Id)
            .HasDefaultValueSql("gen_random_uuid()");

            modelBuilder.Entity<Category>()
            .HasOne(c => c.Image)
            .WithOne(i => i.Category)
            .HasForeignKey<Image>(i => i.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>()
           .HasMany(c => c.Images)
           .WithOne(i => i.Product)
           .HasForeignKey(i => i.ProductId)
           .OnDelete(DeleteBehavior.Cascade);
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
      : base(options)
        {
        }
    }   
}
