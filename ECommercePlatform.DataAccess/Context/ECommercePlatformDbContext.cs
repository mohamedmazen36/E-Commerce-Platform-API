//using System;
//using System.Collections.Generic;
//using ECommercePlatform.DataAccess.Entities;
//using Microsoft.EntityFrameworkCore;
//using AttributeEntity = ECommercePlatform.DataAccess.Entities.Attribute;

//namespace ECommercePlatform.DataAccess.Context;

//public partial class ECommercePlatformDbContext : DbContext
//{
//    //public ECommercePlatformDbContext()
//    //{
//    //}

//    public ECommercePlatformDbContext(
//        DbContextOptions<ECommercePlatformDbContext> options)
//        : base(options)
//    {
//    }

//    public virtual DbSet<Address> Addresses { get; set; }

//    public virtual DbSet<AttributeEntity> Attributes { get; set; }

//    public virtual DbSet<AttributeValue> AttributeValues { get; set; }

//    public virtual DbSet<AuditLog> AuditLogs { get; set; }

//    public virtual DbSet<Brand> Brands { get; set; }

//    public virtual DbSet<Cart> Carts { get; set; }

//    public virtual DbSet<CartItem> CartItems { get; set; }

//    public virtual DbSet<Category> Categories { get; set; }

//    public virtual DbSet<Coupon> Coupons { get; set; }

//    public virtual DbSet<CouponUsage> CouponUsages { get; set; }

//    public virtual DbSet<EmailVerificationToken> EmailVerificationTokens { get; set; }

//    public virtual DbSet<Inventory> Inventories { get; set; }

//    public virtual DbSet<InventoryReservation> InventoryReservations { get; set; }

//    public virtual DbSet<InventoryTransaction> InventoryTransactions { get; set; }

//    public virtual DbSet<Notification> Notifications { get; set; }

//    public virtual DbSet<Order> Orders { get; set; }

//    public virtual DbSet<OrderAddress> OrderAddresses { get; set; }

//    public virtual DbSet<OrderItem> OrderItems { get; set; }

//    public virtual DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }

//    public virtual DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

//    public virtual DbSet<Payment> Payments { get; set; }

//    public virtual DbSet<PaymentTransaction> PaymentTransactions { get; set; }

//    public virtual DbSet<Product> Products { get; set; }

//    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

//    public virtual DbSet<ProductImage> ProductImages { get; set; }

//    public virtual DbSet<ProductVariant> ProductVariants { get; set; }
//    public virtual DbSet<ProductVariantAttribute> ProductVariantAttributes { get; set; }
//    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

//    public virtual DbSet<Refund> Refunds { get; set; }

//    public virtual DbSet<Review> Reviews { get; set; }

//    public virtual DbSet<Role> Roles { get; set; }

//    public virtual DbSet<Shipment> Shipments { get; set; }

//    public virtual DbSet<ShipmentTrackingEvent> ShipmentTrackingEvents { get; set; }

//    public virtual DbSet<ShippingMethod> ShippingMethods { get; set; }

//    public virtual DbSet<User> Users { get; set; }

//    public virtual DbSet<UserRole> UserRoles { get; set; }

//    public virtual DbSet<Warehouse> Warehouses { get; set; }

//    public virtual DbSet<Wishlist> Wishlists { get; set; }

//    public virtual DbSet<WishlistItem> WishlistItems { get; set; }

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        modelBuilder.Entity<Address>(entity =>
//        {
//            entity.Property(e => e.ApartmentNumber).HasMaxLength(50);
//            entity.Property(e => e.BuildingNumber).HasMaxLength(50);
//            entity.Property(e => e.City).HasMaxLength(100);
//            entity.Property(e => e.Country).HasMaxLength(100);

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.FullName).HasMaxLength(200);
//            entity.Property(e => e.PhoneNumber).HasMaxLength(30);
//            entity.Property(e => e.PostalCode).HasMaxLength(20);
//            entity.Property(e => e.State).HasMaxLength(100);
//            entity.Property(e => e.Street).HasMaxLength(250);
//            entity.Property(e => e.UpdatedAt).HasPrecision(0);

//            entity.HasOne(d => d.User)
//                .WithMany(p => p.Addresses)
//                .HasForeignKey(d => d.UserId)
//                .HasConstraintName("FK_Addresses_Users");
//        });

//        modelBuilder.Entity<AttributeEntity>(entity =>
//        {
//            entity.HasIndex(e => e.Name, "UQ_Attributes_Name")
//                .IsUnique();

//            entity.Property(e => e.Name)
//                .HasMaxLength(100);
//        });

//        modelBuilder.Entity<AttributeValue>(entity =>
//        {
//            entity.HasIndex(
//                    e => new { e.AttributeId, e.Value },
//                    "UQ_AttributeValues")
//                .IsUnique();

//            entity.Property(e => e.Value)
//                .HasMaxLength(150);

//            entity.HasOne(d => d.Attribute)
//                .WithMany(p => p.AttributeValues)
//                .HasForeignKey(d => d.AttributeId)
//                .HasConstraintName("FK_AttributeValues_Attributes");
//        });

//        modelBuilder.Entity<AuditLog>(entity =>
//        {
//            entity.Property(e => e.Action)
//                .HasMaxLength(100);

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.EntityName)
//                .HasMaxLength(100);

//            entity.Property(e => e.IpAddress)
//                .HasMaxLength(45);

//            entity.Property(e => e.UserAgent)
//                .HasMaxLength(500);

//            entity.HasOne(d => d.User)
//                .WithMany(p => p.AuditLogs)
//                .HasForeignKey(d => d.UserId)
//                .HasConstraintName("FK_AuditLogs_Users");
//        });

//        modelBuilder.Entity<Brand>(entity =>
//        {
//            entity.HasIndex(e => e.Slug, "UQ_Brands_Slug")
//                .IsUnique();

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.Description)
//                .HasMaxLength(500);

//            entity.Property(e => e.IsActive)
//                .HasDefaultValue(true);

//            entity.Property(e => e.LogoUrl)
//                .HasMaxLength(500);

//            entity.Property(e => e.Name)
//                .HasMaxLength(150);

//            entity.Property(e => e.Slug)
//                .HasMaxLength(180);

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);
//        });

//        modelBuilder.Entity<Cart>(entity =>
//        {
//            entity.HasIndex(e => e.UserId, "UQ_Carts_UserId")
//                .IsUnique();

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.HasOne(d => d.User)
//                .WithOne(p => p.Cart)
//                .HasForeignKey<Cart>(d => d.UserId)
//                .HasConstraintName("FK_Carts_Users");
//        });

//        modelBuilder.Entity<CartItem>(entity =>
//        {
//            entity.HasIndex(
//                    e => new { e.CartId, e.ProductVariantId },
//                    "UQ_CartItems_Cart_Variant")
//                .IsUnique();

//            entity.Property(e => e.AddedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);

//            entity.HasOne(d => d.Cart)
//                .WithMany(p => p.CartItems)
//                .HasForeignKey(d => d.CartId)
//                .HasConstraintName("FK_CartItems_Carts");

//            entity.HasOne(d => d.ProductVariant)
//                .WithMany(p => p.CartItems)
//                .HasForeignKey(d => d.ProductVariantId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_CartItems_Variants");
//        });

//        modelBuilder.Entity<Category>(entity =>
//        {
//            entity.HasIndex(e => e.Slug, "UQ_Categories_Slug")
//                .IsUnique();

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.Description)
//                .HasMaxLength(500);

//            entity.Property(e => e.IsActive)
//                .HasDefaultValue(true);

//            entity.Property(e => e.Name)
//                .HasMaxLength(150);

//            entity.Property(e => e.Slug)
//                .HasMaxLength(180);

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);

//            entity.HasOne(d => d.ParentCategory)
//                .WithMany(p => p.InverseParentCategory)
//                .HasForeignKey(d => d.ParentCategoryId)
//                .HasConstraintName("FK_Categories_Parent");
//        });

//        modelBuilder.Entity<Coupon>(entity =>
//        {
//            entity.HasIndex(e => e.Code, "UQ_Coupons_Code")
//                .IsUnique();

//            entity.Property(e => e.Code)
//                .HasMaxLength(50);

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.DiscountValue)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.ExpiresAt)
//                .HasPrecision(0);

//            entity.Property(e => e.IsActive)
//                .HasDefaultValue(true);

//            entity.Property(e => e.MaximumDiscountAmount)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.MinimumOrderAmount)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.StartsAt)
//                .HasPrecision(0);

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);
//        });

//        modelBuilder.Entity<CouponUsage>(entity =>
//        {
//            entity.HasIndex(e => e.OrderId, "UQ_CouponUsages_Order")
//                .IsUnique();

//            entity.Property(e => e.DiscountAmount)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.UsedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.HasOne(d => d.Coupon)
//                .WithMany(p => p.CouponUsages)
//                .HasForeignKey(d => d.CouponId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_CouponUsages_Coupons");

//            entity.HasOne(d => d.Order)
//                .WithOne(p => p.CouponUsage)
//                .HasForeignKey<CouponUsage>(d => d.OrderId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_CouponUsages_Orders");

//            entity.HasOne(d => d.User)
//                .WithMany(p => p.CouponUsages)
//                .HasForeignKey(d => d.UserId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_CouponUsages_Users");
//        });

//        modelBuilder.Entity<EmailVerificationToken>(entity =>
//        {
//            entity.HasIndex(
//                    e => e.TokenHash,
//                    "UQ_EmailVerificationTokens_TokenHash")
//                .IsUnique();

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.ExpiresAt)
//                .HasPrecision(0);

//            entity.Property(e => e.TokenHash)
//                .HasMaxLength(500);

//            entity.Property(e => e.UsedAt)
//                .HasPrecision(0);

//            entity.HasOne(d => d.User)
//                .WithMany(p => p.EmailVerificationTokens)
//                .HasForeignKey(d => d.UserId)
//                .HasConstraintName("FK_EmailVerificationTokens_Users");
//        });

//        modelBuilder.Entity<Inventory>(entity =>
//        {
//            entity.ToTable("Inventory");

//            entity.HasIndex(
//                    e => new { e.ProductVariantId, e.WarehouseId },
//                    "UQ_Inventory_Variant_Warehouse")
//                .IsUnique();

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.HasOne(d => d.ProductVariant)
//                .WithMany(p => p.Inventories)
//                .HasForeignKey(d => d.ProductVariantId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_Inventory_Variants");

//            entity.HasOne(d => d.Warehouse)
//                .WithMany(p => p.Inventories)
//                .HasForeignKey(d => d.WarehouseId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_Inventory_Warehouses");
//        });

//        modelBuilder.Entity<InventoryReservation>(entity =>
//        {
//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.ExpiresAt)
//                .HasPrecision(0);

//            entity.Property(e => e.ReleasedAt)
//                .HasPrecision(0);

//            entity.HasOne(d => d.Inventory)
//                .WithMany(p => p.InventoryReservations)
//                .HasForeignKey(d => d.InventoryId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_InventoryReservations_Inventory");

//            entity.HasOne(d => d.Order)
//                .WithMany(p => p.InventoryReservations)
//                .HasForeignKey(d => d.OrderId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_InventoryReservations_Orders");
//        });

//        modelBuilder.Entity<InventoryTransaction>(entity =>
//        {
//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.Notes)
//                .HasMaxLength(500);

//            entity.Property(e => e.ReferenceType)
//                .HasMaxLength(50);

//            entity.HasOne(d => d.CreatedByUser)
//                .WithMany(p => p.InventoryTransactions)
//                .HasForeignKey(d => d.CreatedByUserId)
//                .HasConstraintName("FK_InventoryTransactions_Users");

//            entity.HasOne(d => d.Inventory)
//                .WithMany(p => p.InventoryTransactions)
//                .HasForeignKey(d => d.InventoryId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_InventoryTransactions_Inventory");
//        });

//        modelBuilder.Entity<Notification>(entity =>
//        {
//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.Message)
//                .HasMaxLength(1000);

//            entity.Property(e => e.ReadAt)
//                .HasPrecision(0);

//            entity.Property(e => e.RelatedEntityType)
//                .HasMaxLength(100);

//            entity.Property(e => e.Title)
//                .HasMaxLength(200);

//            entity.HasOne(d => d.User)
//                .WithMany(p => p.Notifications)
//                .HasForeignKey(d => d.UserId)
//                .HasConstraintName("FK_Notifications_Users");
//        });

//        modelBuilder.Entity<Order>(entity =>
//        {
//            entity.HasIndex(e => e.OrderNumber, "UQ_Orders_OrderNumber")
//                .IsUnique();

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.CurrencyCode)
//                .HasMaxLength(3)
//                .IsUnicode(false)
//                .HasDefaultValue("EGP")
//                .IsFixedLength();

//            entity.Property(e => e.DiscountAmount)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.Notes)
//                .HasMaxLength(1000);

//            entity.Property(e => e.OrderNumber)
//                .HasMaxLength(50);

//            entity.Property(e => e.ShippingAmount)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.Subtotal)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.TaxAmount)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.TotalAmount)
//                .HasComputedColumnSql(
//                    "((([Subtotal]-[DiscountAmount])+[ShippingAmount])+[TaxAmount])",
//                    true)
//                .HasColumnType("decimal(21, 2)");

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);

//            entity.HasOne(d => d.User)
//                .WithMany(p => p.Orders)
//                .HasForeignKey(d => d.UserId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_Orders_Users");
//        });

//        modelBuilder.Entity<OrderAddress>(entity =>
//        {
//            entity.HasIndex(
//                    e => new { e.OrderId, e.AddressType },
//                    "UQ_OrderAddresses_Order_Type")
//                .IsUnique();

//            entity.Property(e => e.ApartmentNumber)
//                .HasMaxLength(50);

//            entity.Property(e => e.BuildingNumber)
//                .HasMaxLength(50);

//            entity.Property(e => e.City)
//                .HasMaxLength(100);

//            entity.Property(e => e.Country)
//                .HasMaxLength(100);

//            entity.Property(e => e.FullName)
//                .HasMaxLength(200);

//            entity.Property(e => e.PhoneNumber)
//                .HasMaxLength(30);

//            entity.Property(e => e.PostalCode)
//                .HasMaxLength(20);

//            entity.Property(e => e.State)
//                .HasMaxLength(100);

//            entity.Property(e => e.Street)
//                .HasMaxLength(250);

//            entity.HasOne(d => d.Order)
//                .WithMany(p => p.OrderAddresses)
//                .HasForeignKey(d => d.OrderId)
//                .HasConstraintName("FK_OrderAddresses_Orders");
//        });

//        modelBuilder.Entity<OrderItem>(entity =>
//        {
//            entity.Property(e => e.DiscountAmount)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.LineTotal)
//                .HasComputedColumnSql(
//                    "([UnitPrice]*[Quantity]-[DiscountAmount])",
//                    true)
//                .HasColumnType("decimal(30, 2)");

//            entity.Property(e => e.ProductName)
//                .HasMaxLength(250);

//            entity.Property(e => e.Sku)
//                .HasMaxLength(100)
//                .HasColumnName("SKU");

//            entity.Property(e => e.UnitPrice)
//                .HasColumnType("decimal(18, 2)");

//            entity.HasOne(d => d.Order)
//                .WithMany(p => p.OrderItems)
//                .HasForeignKey(d => d.OrderId)
//                .HasConstraintName("FK_OrderItems_Orders");

//            entity.HasOne(d => d.ProductVariant)
//                .WithMany(p => p.OrderItems)
//                .HasForeignKey(d => d.ProductVariantId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_OrderItems_Variants");
//        });

//        modelBuilder.Entity<OrderStatusHistory>(entity =>
//        {
//            entity.ToTable("OrderStatusHistory");

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.Notes)
//                .HasMaxLength(500);

//            entity.HasOne(d => d.ChangedByUser)
//                .WithMany(p => p.OrderStatusHistories)
//                .HasForeignKey(d => d.ChangedByUserId)
//                .HasConstraintName("FK_OrderStatusHistory_Users");

//            entity.HasOne(d => d.Order)
//                .WithMany(p => p.OrderStatusHistories)
//                .HasForeignKey(d => d.OrderId)
//                .HasConstraintName("FK_OrderStatusHistory_Orders");
//        });

//        modelBuilder.Entity<PasswordResetToken>(entity =>
//        {
//            entity.HasIndex(
//                    e => e.TokenHash,
//                    "UQ_PasswordResetTokens_TokenHash")
//                .IsUnique();

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.ExpiresAt)
//                .HasPrecision(0);

//            entity.Property(e => e.TokenHash)
//                .HasMaxLength(500);

//            entity.Property(e => e.UsedAt)
//                .HasPrecision(0);

//            entity.HasOne(d => d.User)
//                .WithMany(p => p.PasswordResetTokens)
//                .HasForeignKey(d => d.UserId)
//                .HasConstraintName("FK_PasswordResetTokens_Users");
//        });

//        modelBuilder.Entity<Payment>(entity =>
//        {
//            entity.Property(e => e.Amount)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.CompletedAt)
//                .HasPrecision(0);

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.CurrencyCode)
//                .HasMaxLength(3)
//                .IsUnicode(false)
//                .HasDefaultValue("EGP")
//                .IsFixedLength();

//            entity.Property(e => e.IdempotencyKey)
//                .HasMaxLength(100);

//            entity.Property(e => e.ProviderName)
//                .HasMaxLength(100);

//            entity.HasOne(d => d.Order)
//                .WithMany(p => p.Payments)
//                .HasForeignKey(d => d.OrderId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_Payments_Orders");
//        });

//        modelBuilder.Entity<PaymentTransaction>(entity =>
//        {
//            entity.Property(e => e.Amount)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.FailureReason)
//                .HasMaxLength(500);

//            entity.Property(e => e.ProviderTransactionId)
//                .HasMaxLength(200);

//            entity.HasOne(d => d.Payment)
//                .WithMany(p => p.PaymentTransactions)
//                .HasForeignKey(d => d.PaymentId)
//                .HasConstraintName("FK_PaymentTransactions_Payments");
//        });

//        modelBuilder.Entity<Product>(entity =>
//        {
//            entity.HasIndex(e => e.Slug, "UQ_Products_Slug")
//                .IsUnique();

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.IsActive)
//                .HasDefaultValue(true);

//            entity.Property(e => e.Name)
//                .HasMaxLength(250);

//            entity.Property(e => e.Slug)
//                .HasMaxLength(300);

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);

//            entity.HasOne(d => d.Brand)
//                .WithMany(p => p.Products)
//                .HasForeignKey(d => d.BrandId)
//                .HasConstraintName("FK_Products_Brands");
//        });

//        modelBuilder.Entity<ProductCategory>(entity =>
//        {
//            entity.HasKey(e => new
//            {
//                e.ProductId,
//                e.CategoryId
//            });

//            entity.HasOne(d => d.Category)
//                .WithMany(p => p.ProductCategories)
//                .HasForeignKey(d => d.CategoryId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_ProductCategories_Categories");

//            entity.HasOne(d => d.Product)
//                .WithMany(p => p.ProductCategories)
//                .HasForeignKey(d => d.ProductId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_ProductCategories_Products");
//        });

//        modelBuilder.Entity<ProductImage>(entity =>
//        {
//            entity.Property(e => e.AltText)
//                .HasMaxLength(250);

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.ImageUrl)
//                .HasMaxLength(500);

//            entity.HasOne(d => d.Product)
//                .WithMany(p => p.ProductImages)
//                .HasForeignKey(d => d.ProductId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_ProductImages_Products");
//        });

//        modelBuilder.Entity<ProductVariant>(entity =>
//        {
//            entity.HasIndex(e => e.Sku, "UQ_ProductVariants_SKU")
//                .IsUnique();

//            entity.Property(e => e.Barcode)
//                .HasMaxLength(100);

//            entity.Property(e => e.CompareAtPrice)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.IsActive)
//                .HasDefaultValue(true);

//            entity.Property(e => e.Price)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.Sku)
//                .HasMaxLength(100)
//                .HasColumnName("SKU");

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);

//            entity.Property(e => e.Weight)
//                .HasColumnType("decimal(10, 3)");

//            entity.HasOne(d => d.Product)
//                .WithMany(p => p.ProductVariants)
//                .HasForeignKey(d => d.ProductId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_Products_Variants");
//        });

//        modelBuilder.Entity<ProductVariantAttribute>(entity =>
//        {
//            // 1. المفتاح المركب
//            entity.HasKey(e => new { e.ProductVariantId, e.AttributeValueId });

//            // 2. العلاقة مع ProductVariant
//            entity.HasOne(d => d.ProductVariant)
//                .WithMany() // أو .WithMany(p => p.ProductVariantAttributes) لو مكسورة Navigation Property عندك
//                .HasForeignKey(d => d.ProductVariantId)
//                .HasConstraintName("FK_ProductVariantAttributes_Variants");

//            // 3. العلاقة مع AttributeValue
//            entity.HasOne(d => d.AttributeValue)
//                .WithMany()
//                .HasForeignKey(d => d.AttributeValueId)
//                .HasConstraintName("FK_ProductVariantAttributes_Values");
//        });

//        modelBuilder.Entity<Refund>(entity =>
//        {
//            entity.Property(e => e.Amount)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.ProcessedAt)
//                .HasPrecision(0);

//            entity.Property(e => e.ProviderRefundId)
//                .HasMaxLength(200);

//            entity.Property(e => e.Reason)
//                .HasMaxLength(500);

//            entity.HasOne(d => d.Payment)
//                .WithMany(p => p.Refunds)
//                .HasForeignKey(d => d.PaymentId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_Refunds_Payments");

//            entity.HasOne(d => d.ProcessedByUser)
//                .WithMany(p => p.Refunds)
//                .HasForeignKey(d => d.ProcessedByUserId)
//                .HasConstraintName("FK_Refunds_Users");
//        });

//        modelBuilder.Entity<Review>(entity =>
//        {
//            entity.HasIndex(
//                    e => new { e.UserId, e.ProductId },
//                    "UQ_Reviews_User_Product")
//                .IsUnique();

//            entity.Property(e => e.Comment)
//                .HasMaxLength(2000);

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.ImageUrl)
//                .HasMaxLength(500);

//            entity.Property(e => e.Title)
//                .HasMaxLength(200);

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);

//            entity.HasOne(d => d.Order)
//                .WithMany(p => p.Reviews)
//                .HasForeignKey(d => d.OrderId)
//                .HasConstraintName("FK_Reviews_Orders");

//            entity.HasOne(d => d.Product)
//                .WithMany(p => p.Reviews)
//                .HasForeignKey(d => d.ProductId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_Reviews_Products");

//            entity.HasOne(d => d.User)
//                .WithMany(p => p.Reviews)
//                .HasForeignKey(d => d.UserId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_Reviews_Users");
//        });

//        modelBuilder.Entity<Role>(entity =>
//        {
//            entity.HasIndex(e => e.Name, "UQ_Roles_Name")
//                .IsUnique();

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.Description)
//                .HasMaxLength(250);

//            entity.Property(e => e.Name)
//                .HasMaxLength(50);
//        });

//        modelBuilder.Entity<Shipment>(entity =>
//        {
//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.DeliveredAt)
//                .HasPrecision(0);

//            entity.Property(e => e.ShippedAt)
//                .HasPrecision(0);

//            entity.Property(e => e.TrackingNumber)
//                .HasMaxLength(100);

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);

//            entity.HasOne(d => d.Order)
//                .WithMany(p => p.Shipments)
//                .HasForeignKey(d => d.OrderId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_Shipments_Orders");

//            entity.HasOne(d => d.ShippingMethod)
//                .WithMany(p => p.Shipments)
//                .HasForeignKey(d => d.ShippingMethodId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_Shipments_ShippingMethods");
//        });

//        modelBuilder.Entity<ShipmentTrackingEvent>(entity =>
//        {
//            entity.Property(e => e.Description)
//                .HasMaxLength(500);

//            entity.Property(e => e.EventAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.Location)
//                .HasMaxLength(250);

//            entity.HasOne(d => d.Shipment)
//                .WithMany(p => p.ShipmentTrackingEvents)
//                .HasForeignKey(d => d.ShipmentId)
//                .HasConstraintName("FK_ShipmentTrackingEvents_Shipments");
//        });

//        modelBuilder.Entity<ShippingMethod>(entity =>
//        {
//            entity.HasIndex(e => e.Name, "UQ_ShippingMethods_Name")
//                .IsUnique();

//            entity.Property(e => e.Cost)
//                .HasColumnType("decimal(18, 2)");

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.Description)
//                .HasMaxLength(300);

//            entity.Property(e => e.IsActive)
//                .HasDefaultValue(true);

//            entity.Property(e => e.Name)
//                .HasMaxLength(100);
//        });

//        modelBuilder.Entity<User>(entity =>
//        {
//            entity.HasIndex(e => e.Email, "UQ_Users_Email")
//                .IsUnique();

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.Email)
//                .HasMaxLength(255);

//            entity.Property(e => e.FirstName)
//                .HasMaxLength(100);

//            entity.Property(e => e.IsActive)
//                .HasDefaultValue(true);

//            entity.Property(e => e.LastName)
//                .HasMaxLength(100);

//            entity.Property(e => e.PasswordHash)
//                .HasMaxLength(500);

//            entity.Property(e => e.PhoneNumber)
//                .HasMaxLength(30);

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);
//        });

//        modelBuilder.Entity<UserRole>(entity =>
//        {
//            entity.HasKey(e => new
//            {
//                e.UserId,
//                e.RoleId
//            });

//            entity.Property(e => e.AssignedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.HasOne(d => d.Role)
//                .WithMany(p => p.UserRoles)
//                .HasForeignKey(d => d.RoleId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_UserRoles_Roles");

//            entity.HasOne(d => d.User)
//                .WithMany(p => p.UserRoles)
//                .HasForeignKey(d => d.UserId)
//                .HasConstraintName("FK_UserRoles_Users");
//        });

//        modelBuilder.Entity<Warehouse>(entity =>
//        {
//            entity.HasIndex(e => e.Code, "UQ_Warehouses_Code")
//                .IsUnique();

//            entity.Property(e => e.AddressLine)
//                .HasMaxLength(250);

//            entity.Property(e => e.City)
//                .HasMaxLength(100);

//            entity.Property(e => e.Code)
//                .HasMaxLength(50);

//            entity.Property(e => e.Country)
//                .HasMaxLength(100);

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.IsActive)
//                .HasDefaultValue(true);

//            entity.Property(e => e.Name)
//                .HasMaxLength(150);

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);
//        });

//        modelBuilder.Entity<Wishlist>(entity =>
//        {
//            entity.HasIndex(e => e.UserId, "UQ_Wishlists_User")
//                .IsUnique();

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.Property(e => e.UpdatedAt)
//                .HasPrecision(0);

//            entity.HasOne(d => d.User)
//                .WithOne(p => p.Wishlist)
//                .HasForeignKey<Wishlist>(d => d.UserId)
//                .HasConstraintName("FK_Wishlists_Users");
//        });

//        modelBuilder.Entity<WishlistItem>(entity =>
//        {
//            entity.HasIndex(
//                    e => new { e.WishlistId, e.ProductId },
//                    "UQ_WishlistItems_Wishlist_Product")
//                .IsUnique();

//            entity.Property(e => e.AddedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");

//            entity.HasOne(d => d.Product)
//                .WithMany(p => p.WishlistItems)
//                .HasForeignKey(d => d.ProductId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_WishlistItems_Products");

//            entity.HasOne(d => d.Wishlist)
//                .WithMany(p => p.WishlistItems)
//                .HasForeignKey(d => d.WishlistId)
//                .HasConstraintName("FK_WishlistItems_Wishlists");
//        });

//        OnModelCreatingPartial(modelBuilder);
//    }

//    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
//}
using System;
using System.Collections.Generic;
using ECommercePlatform.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using AttributeEntity = ECommercePlatform.DataAccess.Entities.Attribute;

namespace ECommercePlatform.DataAccess.Context;

public partial class ECommercePlatformDbContext : DbContext
{
    //public ECommercePlatformDbContext()
    //{
    //}

    public ECommercePlatformDbContext(
        DbContextOptions<ECommercePlatformDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<AttributeEntity> Attributes { get; set; }

    public virtual DbSet<AttributeValue> AttributeValues { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<Cart> Carts { get; set; }

    public virtual DbSet<CartItem> CartItems { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Coupon> Coupons { get; set; }

    public virtual DbSet<CouponUsage> CouponUsages { get; set; }

    public virtual DbSet<EmailVerificationToken> EmailVerificationTokens { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<InventoryReservation> InventoryReservations { get; set; }

    public virtual DbSet<InventoryTransaction> InventoryTransactions { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderAddress> OrderAddresses { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }

    public virtual DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentTransaction> PaymentTransactions { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

    public virtual DbSet<ProductImage> ProductImages { get; set; }

    public virtual DbSet<ProductVariant> ProductVariants { get; set; }

    public virtual DbSet<ProductVariantAttribute> ProductVariantAttributes { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Refund> Refunds { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Shipment> Shipments { get; set; }

    public virtual DbSet<ShipmentTrackingEvent> ShipmentTrackingEvents { get; set; }

    public virtual DbSet<ShippingMethod> ShippingMethods { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<Warehouse> Warehouses { get; set; }

    public virtual DbSet<Wishlist> Wishlists { get; set; }

    public virtual DbSet<WishlistItem> WishlistItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.Property(e => e.ApartmentNumber).HasMaxLength(50);
            entity.Property(e => e.BuildingNumber).HasMaxLength(50);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.PhoneNumber).HasMaxLength(30);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.State).HasMaxLength(100);
            entity.Property(e => e.Street).HasMaxLength(250);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.User)
                .WithMany(p => p.Addresses)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Addresses_Users");
        });

        modelBuilder.Entity<AttributeEntity>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Attributes_Name")
                .IsUnique();

            entity.Property(e => e.Name)
                .HasMaxLength(100);
        });

        modelBuilder.Entity<AttributeValue>(entity =>
        {
            entity.HasIndex(
                    e => new { e.AttributeId, e.Value },
                    "UQ_AttributeValues")
                .IsUnique();

            entity.Property(e => e.Value)
                .HasMaxLength(150);

            entity.HasOne(d => d.Attribute)
                .WithMany(p => p.AttributeValues)
                .HasForeignKey(d => d.AttributeId)
                .HasConstraintName("FK_AttributeValues_Attributes");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(e => e.Action)
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.EntityName)
                .HasMaxLength(100);

            entity.Property(e => e.IpAddress)
                .HasMaxLength(45);

            entity.Property(e => e.UserAgent)
                .HasMaxLength(500);

            entity.HasOne(d => d.User)
                .WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_AuditLogs_Users");
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasIndex(e => e.Slug, "UQ_Brands_Slug")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.Description)
                .HasMaxLength(500);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.LogoUrl)
                .HasMaxLength(500);

            entity.Property(e => e.Name)
                .HasMaxLength(150);

            entity.Property(e => e.Slug)
                .HasMaxLength(180);

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Carts_UserId")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.User)
                .WithOne(p => p.Cart)
                .HasForeignKey<Cart>(d => d.UserId)
                .HasConstraintName("FK_Carts_Users");
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasIndex(
                    e => new { e.CartId, e.ProductVariantId },
                    "UQ_CartItems_Cart_Variant")
                .IsUnique();

            entity.Property(e => e.AddedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);

            entity.HasOne(d => d.Cart)
                .WithMany(p => p.CartItems)
                .HasForeignKey(d => d.CartId)
                .HasConstraintName("FK_CartItems_Carts");

            entity.HasOne(d => d.ProductVariant)
                .WithMany(p => p.CartItems)
                .HasForeignKey(d => d.ProductVariantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CartItems_Variants");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(e => e.Slug, "UQ_Categories_Slug")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.Description)
                .HasMaxLength(500);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.Name)
                .HasMaxLength(150);

            entity.Property(e => e.Slug)
                .HasMaxLength(180);

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);

            entity.HasOne(d => d.ParentCategory)
                .WithMany(p => p.InverseParentCategory)
                .HasForeignKey(d => d.ParentCategoryId)
                .HasConstraintName("FK_Categories_Parent");
        });

        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.HasIndex(e => e.Code, "UQ_Coupons_Code")
                .IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(50);

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.DiscountValue)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.ExpiresAt)
                .HasPrecision(0);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.MaximumDiscountAmount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.MinimumOrderAmount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.StartsAt)
                .HasPrecision(0);

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);
        });

        modelBuilder.Entity<CouponUsage>(entity =>
        {
            entity.HasIndex(e => e.OrderId, "UQ_CouponUsages_Order")
                .IsUnique();

            entity.Property(e => e.DiscountAmount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.UsedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Coupon)
                .WithMany(p => p.CouponUsages)
                .HasForeignKey(d => d.CouponId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CouponUsages_Coupons");

            entity.HasOne(d => d.Order)
                .WithOne(p => p.CouponUsage)
                .HasForeignKey<CouponUsage>(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CouponUsages_Orders");

            entity.HasOne(d => d.User)
                .WithMany(p => p.CouponUsages)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CouponUsages_Users");
        });

        modelBuilder.Entity<EmailVerificationToken>(entity =>
        {
            entity.HasIndex(
                    e => e.TokenHash,
                    "UQ_EmailVerificationTokens_TokenHash")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.ExpiresAt)
                .HasPrecision(0);

            entity.Property(e => e.TokenHash)
                .HasMaxLength(500);

            entity.Property(e => e.UsedAt)
                .HasPrecision(0);

            entity.HasOne(d => d.User)
                .WithMany(p => p.EmailVerificationTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_EmailVerificationTokens_Users");
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.ToTable("Inventory");

            entity.HasIndex(
                    e => new { e.ProductVariantId, e.WarehouseId },
                    "UQ_Inventory_Variant_Warehouse")
                .IsUnique();

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.ProductVariant)
                .WithMany(p => p.Inventories)
                .HasForeignKey(d => d.ProductVariantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_Variants");

            entity.HasOne(d => d.Warehouse)
                .WithMany(p => p.Inventories)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_Warehouses");
        });

        modelBuilder.Entity<InventoryReservation>(entity =>
        {
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.ExpiresAt)
                .HasPrecision(0);

            entity.Property(e => e.ReleasedAt)
                .HasPrecision(0);

            entity.HasOne(d => d.Inventory)
                .WithMany(p => p.InventoryReservations)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryReservations_Inventory");

            entity.HasOne(d => d.Order)
                .WithMany(p => p.InventoryReservations)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryReservations_Orders");
        });

        modelBuilder.Entity<InventoryTransaction>(entity =>
        {
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.Notes)
                .HasMaxLength(500);

            entity.Property(e => e.ReferenceType)
                .HasMaxLength(50);

            entity.HasOne(d => d.CreatedByUser)
                .WithMany(p => p.InventoryTransactions)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_InventoryTransactions_Users");

            entity.HasOne(d => d.Inventory)
                .WithMany(p => p.InventoryTransactions)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryTransactions_Inventory");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.Message)
                .HasMaxLength(1000);

            entity.Property(e => e.ReadAt)
                .HasPrecision(0);

            entity.Property(e => e.RelatedEntityType)
                .HasMaxLength(100);

            entity.Property(e => e.Title)
                .HasMaxLength(200);

            entity.HasOne(d => d.User)
                .WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Notifications_Users");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasIndex(e => e.OrderNumber, "UQ_Orders_OrderNumber")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("EGP")
                .IsFixedLength();

            entity.Property(e => e.DiscountAmount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.Notes)
                .HasMaxLength(1000);

            entity.Property(e => e.OrderNumber)
                .HasMaxLength(50);

            entity.Property(e => e.ShippingAmount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.Subtotal)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.TaxAmount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.TotalAmount)
                .HasComputedColumnSql(
                    "((([Subtotal]-[DiscountAmount])+[ShippingAmount])+[TaxAmount])",
                    true)
                .HasColumnType("decimal(21, 2)");

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);

            entity.HasOne(d => d.User)
                .WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Users");
        });

        modelBuilder.Entity<OrderAddress>(entity =>
        {
            entity.HasIndex(
                    e => new { e.OrderId, e.AddressType },
                    "UQ_OrderAddresses_Order_Type")
                .IsUnique();

            entity.Property(e => e.ApartmentNumber)
                .HasMaxLength(50);

            entity.Property(e => e.BuildingNumber)
                .HasMaxLength(50);

            entity.Property(e => e.City)
                .HasMaxLength(100);

            entity.Property(e => e.Country)
                .HasMaxLength(100);

            entity.Property(e => e.FullName)
                .HasMaxLength(200);

            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(30);

            entity.Property(e => e.PostalCode)
                .HasMaxLength(20);

            entity.Property(e => e.State)
                .HasMaxLength(100);

            entity.Property(e => e.Street)
                .HasMaxLength(250);

            entity.HasOne(d => d.Order)
                .WithMany(p => p.OrderAddresses)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_OrderAddresses_Orders");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(e => e.DiscountAmount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.LineTotal)
                .HasComputedColumnSql(
                    "([UnitPrice]*[Quantity]-[DiscountAmount])",
                    true)
                .HasColumnType("decimal(30, 2)");

            entity.Property(e => e.ProductName)
                .HasMaxLength(250);

            entity.Property(e => e.Sku)
                .HasMaxLength(100)
                .HasColumnName("SKU");

            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Order)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_OrderItems_Orders");

            entity.HasOne(d => d.ProductVariant)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductVariantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Variants");
        });

        modelBuilder.Entity<OrderStatusHistory>(entity =>
        {
            entity.ToTable("OrderStatusHistory");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.Notes)
                .HasMaxLength(500);

            entity.HasOne(d => d.ChangedByUser)
                .WithMany(p => p.OrderStatusHistories)
                .HasForeignKey(d => d.ChangedByUserId)
                .HasConstraintName("FK_OrderStatusHistory_Users");

            entity.HasOne(d => d.Order)
                .WithMany(p => p.OrderStatusHistories)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_OrderStatusHistory_Orders");
        });

        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.HasIndex(
                    e => e.TokenHash,
                    "UQ_PasswordResetTokens_TokenHash")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.ExpiresAt)
                .HasPrecision(0);

            entity.Property(e => e.TokenHash)
                .HasMaxLength(500);

            entity.Property(e => e.UsedAt)
                .HasPrecision(0);

            entity.HasOne(d => d.User)
                .WithMany(p => p.PasswordResetTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_PasswordResetTokens_Users");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.CompletedAt)
                .HasPrecision(0);

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("EGP")
                .IsFixedLength();

            entity.Property(e => e.IdempotencyKey)
                .HasMaxLength(100);

            entity.Property(e => e.ProviderName)
                .HasMaxLength(100);

            entity.HasOne(d => d.Order)
                .WithMany(p => p.Payments)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Orders");
        });

        modelBuilder.Entity<PaymentTransaction>(entity =>
        {
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.FailureReason)
                .HasMaxLength(500);

            entity.Property(e => e.ProviderTransactionId)
                .HasMaxLength(200);

            entity.HasOne(d => d.Payment)
                .WithMany(p => p.PaymentTransactions)
                .HasForeignKey(d => d.PaymentId)
                .HasConstraintName("FK_PaymentTransactions_Payments");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(e => e.Slug, "UQ_Products_Slug")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.Name)
                .HasMaxLength(250);

            entity.Property(e => e.Slug)
                .HasMaxLength(300);

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);

            entity.HasOne(d => d.Brand)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK_Products_Brands");
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(e => new
            {
                e.ProductId,
                e.CategoryId
            });

            entity.HasOne(d => d.Category)
                .WithMany(p => p.ProductCategories)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductCategories_Categories");

            entity.HasOne(d => d.Product)
                .WithMany(p => p.ProductCategories)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductCategories_Products");
        });

        modelBuilder.Entity<ProductImage>(entity =>
        {
            entity.Property(e => e.AltText)
                .HasMaxLength(250);

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.ImageUrl)
                .HasMaxLength(500);

            entity.HasOne(d => d.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductImages_Products");
        });

        modelBuilder.Entity<ProductVariant>(entity =>
        {
            entity.HasIndex(e => e.Sku, "UQ_ProductVariants_SKU")
                .IsUnique();

            entity.Property(e => e.Barcode)
                .HasMaxLength(100);

            entity.Property(e => e.CompareAtPrice)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.Price)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.Sku)
                .HasMaxLength(100)
                .HasColumnName("SKU");

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);

            entity.Property(e => e.Weight)
                .HasColumnType("decimal(10, 3)");

            entity.HasOne(d => d.Product)
                .WithMany(p => p.ProductVariants)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Products_Variants");
        });

        // ProductVariantAttribute
        modelBuilder.Entity<ProductVariantAttribute>(entity =>
        {
            entity.HasKey(e => new
            {
                e.ProductVariantId,
                e.AttributeValueId
            });

            entity.HasOne(d => d.ProductVariant)
                .WithMany(p => p.ProductVariantAttributes)
                .HasForeignKey(d => d.ProductVariantId)
                .HasConstraintName("FK_ProductVariantAttributes_Variants");

            entity.HasOne(d => d.AttributeValue)
                .WithMany(p => p.ProductVariantAttributes)
                .HasForeignKey(d => d.AttributeValueId)
                .HasConstraintName("FK_ProductVariantAttributes_Values");
        });

        modelBuilder.Entity<Refund>(entity =>
        {
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.ProcessedAt)
                .HasPrecision(0);

            entity.Property(e => e.ProviderRefundId)
                .HasMaxLength(200);

            entity.Property(e => e.Reason)
                .HasMaxLength(500);

            entity.HasOne(d => d.Payment)
                .WithMany(p => p.Refunds)
                .HasForeignKey(d => d.PaymentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Refunds_Payments");

            entity.HasOne(d => d.ProcessedByUser)
                .WithMany(p => p.Refunds)
                .HasForeignKey(d => d.ProcessedByUserId)
                .HasConstraintName("FK_Refunds_Users");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasIndex(
                    e => new { e.UserId, e.ProductId },
                    "UQ_Reviews_User_Product")
                .IsUnique();

            entity.Property(e => e.Comment)
                .HasMaxLength(2000);

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.ImageUrl)
                .HasMaxLength(500);

            entity.Property(e => e.Title)
                .HasMaxLength(200);

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);

            entity.HasOne(d => d.Order)
                .WithMany(p => p.Reviews)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_Reviews_Orders");

            entity.HasOne(d => d.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reviews_Products");

            entity.HasOne(d => d.User)
                .WithMany(p => p.Reviews)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reviews_Users");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Roles_Name")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.Description)
                .HasMaxLength(250);

            entity.Property(e => e.Name)
                .HasMaxLength(50);
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.DeliveredAt)
                .HasPrecision(0);

            entity.Property(e => e.ShippedAt)
                .HasPrecision(0);

            entity.Property(e => e.TrackingNumber)
                .HasMaxLength(100);

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);

            entity.HasOne(d => d.Order)
                .WithMany(p => p.Shipments)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Shipments_Orders");

            entity.HasOne(d => d.ShippingMethod)
                .WithMany(p => p.Shipments)
                .HasForeignKey(d => d.ShippingMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Shipments_ShippingMethods");
        });

        modelBuilder.Entity<ShipmentTrackingEvent>(entity =>
        {
            entity.Property(e => e.Description)
                .HasMaxLength(500);

            entity.Property(e => e.EventAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.Location)
                .HasMaxLength(250);

            entity.HasOne(d => d.Shipment)
                .WithMany(p => p.ShipmentTrackingEvents)
                .HasForeignKey(d => d.ShipmentId)
                .HasConstraintName("FK_ShipmentTrackingEvents_Shipments");
        });

        modelBuilder.Entity<ShippingMethod>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_ShippingMethods_Name")
                .IsUnique();

            entity.Property(e => e.Cost)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.Description)
                .HasMaxLength(300);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.Name)
                .HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email, "UQ_Users_Email")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.Email)
                .HasMaxLength(255);

            entity.Property(e => e.FirstName)
                .HasMaxLength(100);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.LastName)
                .HasMaxLength(100);

            entity.Property(e => e.PasswordHash)
                .HasMaxLength(500);

            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(30);

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new
            {
                e.UserId,
                e.RoleId
            });

            entity.Property(e => e.AssignedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Role)
                .WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRoles_Roles");

            entity.HasOne(d => d.User)
                .WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserRoles_Users");
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.HasIndex(e => e.Code, "UQ_Warehouses_Code")
                .IsUnique();

            entity.Property(e => e.AddressLine)
                .HasMaxLength(250);

            entity.Property(e => e.City)
                .HasMaxLength(100);

            entity.Property(e => e.Code)
                .HasMaxLength(50);

            entity.Property(e => e.Country)
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.Name)
                .HasMaxLength(150);

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);
        });

        modelBuilder.Entity<Wishlist>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Wishlists_User")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0);

            entity.HasOne(d => d.User)
                .WithOne(p => p.Wishlist)
                .HasForeignKey<Wishlist>(d => d.UserId)
                .HasConstraintName("FK_Wishlists_Users");
        });

        modelBuilder.Entity<WishlistItem>(entity =>
        {
            entity.HasIndex(
                    e => new { e.WishlistId, e.ProductId },
                    "UQ_WishlistItems_Wishlist_Product")
                .IsUnique();

            entity.Property(e => e.AddedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Product)
                .WithMany(p => p.WishlistItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WishlistItems_Products");

            entity.HasOne(d => d.Wishlist)
                .WithMany(p => p.WishlistItems)
                .HasForeignKey(d => d.WishlistId)
                .HasConstraintName("FK_WishlistItems_Wishlists");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}