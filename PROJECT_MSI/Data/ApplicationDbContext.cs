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
        public DbSet<Review> Reviews => Set<Review>();

        public DbSet<ReviewInteraction> ReviewInteractions { get; set; }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<RentalOrder> RentalOrders => Set<RentalOrder>();
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<MembershipRank> MembershipRanks => Set<MembershipRank>();
        public DbSet<UserMembership> UserMemberships => Set<UserMembership>();
        public DbSet<Voucher> Vouchers => Set<Voucher>();
        public DbSet<UserVoucher> UserVouchers => Set<UserVoucher>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        public DbSet<BusinessProfile> BusinessProfiles => Set<BusinessProfile>();
        public DbSet<BusinessCartItem> BusinessCartItems => Set<BusinessCartItem>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();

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

            modelBuilder.Entity<Review>()
                .HasMany(r => r.Interactions)
                .WithOne(ri => ri.Review)
                .HasForeignKey(ri => ri.ReviewId)
                .OnDelete(DeleteBehavior.NoAction); // Tránh multiple cascade paths

            modelBuilder.Entity<ReviewInteraction>()
                .HasOne(ri => ri.User)
                .WithMany()
                .HasForeignKey(ri => ri.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Định nghĩa mối quan hệ giữa UserProfile và ApplicationUser
            modelBuilder.Entity<UserProfile>()
                .HasOne(up => up.User)
                .WithMany()
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Định nghĩa mối quan hệ giữa UserMembership và ApplicationUser
            modelBuilder.Entity<UserMembership>()
                .HasOne(um => um.User)
                .WithMany()
                .HasForeignKey(um => um.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Định nghĩa mối quan hệ giữa UserMembership và MembershipRank
            modelBuilder.Entity<UserMembership>()
                .HasOne(um => um.MembershipRank)
                .WithMany(mr => mr.UserMemberships)
                .HasForeignKey(um => um.MembershipRankId)
                .OnDelete(DeleteBehavior.Restrict);

            // Định nghĩa mối quan hệ giữa Voucher và ApplicationUser (CreatedBy)
            modelBuilder.Entity<Voucher>()
                .HasOne(v => v.CreatedByUser)
                .WithMany()
                .HasForeignKey(v => v.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // Định nghĩa mối quan hệ giữa UserVoucher và ApplicationUser
            modelBuilder.Entity<UserVoucher>()
                .HasOne(uv => uv.User)
                .WithMany()
                .HasForeignKey(uv => uv.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Định nghĩa mối quan hệ giữa UserVoucher và Voucher
            modelBuilder.Entity<UserVoucher>()
                .HasOne(uv => uv.Voucher)
                .WithMany(v => v.UserVouchers)
                .HasForeignKey(uv => uv.VoucherId)
                .OnDelete(DeleteBehavior.Restrict);

            // Định nghĩa mối quan hệ giữa UserVoucher và RentalOrder
            modelBuilder.Entity<UserVoucher>()
                .HasOne(uv => uv.RentalOrder)
                .WithMany()
                .HasForeignKey(uv => uv.RentalOrderId)
                .OnDelete(DeleteBehavior.NoAction);

            // Cấu hình precision cho các decimal fields
            modelBuilder.Entity<MembershipRank>()
                .Property(mr => mr.DiscountPercentage)
                .HasPrecision(5, 2); // Cho phép giá trị từ 0.00 đến 100.00
            modelBuilder.Entity<Voucher>()
                .Property(v => v.DiscountValue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Voucher>()
                .Property(v => v.MaxDiscountAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Voucher>()
                .Property(v => v.MinOrderAmount)
                .HasPrecision(18, 2);

            // Định nghĩa mối quan hệ giữa ChatMessage và ApplicationUser (Sender)
            modelBuilder.Entity<ChatMessage>()
                .HasOne(cm => cm.Sender)
                .WithMany()
                .HasForeignKey(cm => cm.SenderId)
                .OnDelete(DeleteBehavior.NoAction);

            // Định nghĩa mối quan hệ giữa ChatMessage và ApplicationUser (Receiver)
            modelBuilder.Entity<ChatMessage>()
                .HasOne(cm => cm.Receiver)
                .WithMany()
                .HasForeignKey(cm => cm.ReceiverId)
                .OnDelete(DeleteBehavior.NoAction);

            // Định nghĩa mối quan hệ giữa BusinessProfile và ApplicationUser
            modelBuilder.Entity<BusinessProfile>()
                .HasOne(bp => bp.User)
                .WithMany()
                .HasForeignKey(bp => bp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Định nghĩa mối quan hệ giữa BusinessCartItem và ApplicationUser
            modelBuilder.Entity<BusinessCartItem>()
                .HasOne(bci => bci.User)
                .WithMany()
                .HasForeignKey(bci => bci.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Định nghĩa mối quan hệ giữa BusinessCartItem và Product
            modelBuilder.Entity<BusinessCartItem>()
                .HasOne(bci => bci.Product)
                .WithMany()
                .HasForeignKey(bci => bci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Định nghĩa mối quan hệ giữa ProductImage và Product
            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

}