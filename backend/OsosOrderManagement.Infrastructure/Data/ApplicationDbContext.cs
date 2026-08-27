using Microsoft.EntityFrameworkCore;
using OsosOrderManagement.Application.Common.Interfaces;
using OsosOrderManagement.Domain.Entities;

namespace OsosOrderManagement.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
           
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderLineItem> OrderLineItems => Set<OrderLineItem>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    UnitPrice = 500m,
                    AvailableStock = 20,
                    ReservedStock = 0
                },
                new Product
                {
                    Id = 2,
                    Name = "Keyboard",
                    UnitPrice = 50m,
                    AvailableStock = 50,
                    ReservedStock = 0
                },
                new Product
                {
                    Id = 3,
                    Name = "Mouse",
                    UnitPrice = 25m,
                    AvailableStock = 100,
                    ReservedStock = 0
                }
            );

            //(User Configuration)
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            });

            //(Product Configuration)
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(150);
                entity.Property(p => p.UnitPrice).HasColumnType("decimal(18,2)");
            });

            //(Order Configuration)
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.Property(o => o.OrderNumber).IsRequired().HasMaxLength(50);
                
                entity.Property(o => o.SubTotal).HasColumnType("decimal(18,2)");
                entity.Property(o => o.DiscountTotal).HasColumnType("decimal(18,2)");
                entity.Property(o => o.GrandTotal).HasColumnType("decimal(18,2)");

                //order relation with user (User 1 -> N Order)
                entity.HasOne(o => o.PlacedByUser)
                        .WithMany(u => u.Orders)
                        .HasForeignKey(o => o.PlacedByUserId)
                        .OnDelete(DeleteBehavior.Restrict);
            });

            //(OrderLineItem Configuration)
            modelBuilder.Entity<OrderLineItem>(entity =>
            {
                entity.HasKey(li => li.Id);
                entity.Property(li => li.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(li => li.LineDiscount).HasColumnType("decimal(18,2)");
                entity.Property(li => li.LineTotal).HasColumnType("decimal(18,2)");

                // relationship between the order item and the main order
                entity.HasOne(li => li.Order)
                        .WithMany(o => o.LineItems)
                        .HasForeignKey(li => li.OrderId)
                        .OnDelete(DeleteBehavior.Cascade);

                // relationship between the order item and the product
                entity.HasOne(li => li.Product)
                        .WithMany()
                        .HasForeignKey(li => li.ProductId)
                        .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
