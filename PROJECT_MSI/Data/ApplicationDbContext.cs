using Microsoft.EntityFrameworkCore;
using PROJECT_MSI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;



namespace CosplayRentalWeb.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        //public DbSet<User> Users => Set<User>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<RentalOrder> RentalOrders => Set<RentalOrder>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Định nghĩa mối quan hệ giữa Category và Product
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId);

            // Định nghĩa mối quan hệ giữa RentalOrder và Product/User
            modelBuilder.Entity<RentalOrder>()
                .HasOne(r => r.Product)
                .WithMany()
                .HasForeignKey(r => r.ProductId);
            modelBuilder.Entity<RentalOrder>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Product>()
                .Property(p => p.PricePerDay)
                .HasPrecision(18, 2); // hoặc giá trị bạn mong muốn
        }
    }

}