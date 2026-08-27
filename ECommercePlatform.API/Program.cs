using ECommercePlatform.Application.Services;
using ECommercePlatform.Business.Repositories.Implementations;
using ECommercePlatform.Business.Services.Implementations;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories;
using ECommercePlatform.DataAccess.Repositories.Implementations;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==================================================
// DbContext
// ==================================================

builder.Services.AddDbContext<ECommercePlatformDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ==================================================
// AuditLog
// ==================================================

builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();

// ==================================================
// User
// ==================================================

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

// ==================================================
// JWT & Authentication
// ==================================================

builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// ==================================================
// Role
// ==================================================

builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();

// ==================================================
// UserRole
// ==================================================

builder.Services.AddScoped<IUserRoleRepository, UserRoleRepository>();
builder.Services.AddScoped<IUserRoleService, UserRoleService>();

// ==================================================
// Address
// ==================================================

builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IAddressService, AddressService>();

// ==================================================
// Attribute
// ==================================================

builder.Services.AddScoped<IAttributeRepository, AttributeRepository>();
builder.Services.AddScoped<IAttributeService, AttributeService>();

// ==================================================
// AttributeValue
// ==================================================

builder.Services.AddScoped<IAttributeValueRepository, AttributeValueRepository>();
builder.Services.AddScoped<IAttributeValueService, AttributeValueService>();

// ==================================================
// Brand
// ==================================================

builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<IBrandService, BrandService>();

// ==================================================
// Cart
// ==================================================

builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartService, CartService>();

// ==================================================
// Product
// ==================================================

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// ==================================================
// ProductImage
// ==================================================

builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();
builder.Services.AddScoped<IProductImageService, ProductImageService>();

// ==================================================
// Order
// ==================================================

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

// ==================================================
// OrderAddress
// ==================================================

builder.Services.AddScoped<IOrderAddressRepository, OrderAddressRepository>();
builder.Services.AddScoped<IOrderAddressService, OrderAddressService>();

// ==================================================
// Wishlist
// ==================================================

builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
builder.Services.AddScoped<IWishlistService, WishlistService>();

// ==================================================
// WishlistItem
// ==================================================

builder.Services.AddScoped<IWishlistItemRepository, WishlistItemRepository>();
builder.Services.AddScoped<IWishlistItemService, WishlistItemService>();

// ==================================================
// Warehouse
// ==================================================

builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();

// ==================================================
// ShippingMethod
// ==================================================

builder.Services.AddScoped<IShippingMethodRepository, ShippingMethodRepository>();
builder.Services.AddScoped<IShippingMethodService, ShippingMethodService>();

// ==================================================
// Shipment
// ==================================================

builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();
builder.Services.AddScoped<IShipmentService, ShipmentService>();

// ==================================================
// ShipmentTrackingEvent
// ==================================================

builder.Services.AddScoped<IShipmentTrackingEventRepository, ShipmentTrackingEventRepository>();
builder.Services.AddScoped<IShipmentTrackingEventService, ShipmentTrackingEventService>();

// ==================================================
// Review
// ==================================================

builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IReviewService, ReviewService>();

// ==================================================
// ProductVariant
// ==================================================

builder.Services.AddScoped<IProductVariantRepository, ProductVariantRepository>();
builder.Services.AddScoped<IProductVariantService, ProductVariantService>();

// ==================================================
// Coupon
// ==================================================

builder.Services.AddScoped<ICouponRepository, CouponRepository>();
builder.Services.AddScoped<ICouponService, CouponService>();

// ==================================================
// CouponUsage
// ==================================================

builder.Services.AddScoped<ICouponUsageRepository, CouponUsageRepository>();
builder.Services.AddScoped<ICouponUsageService, CouponUsageService>();

// ==================================================
// Inventory
// ==================================================

builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IInventoryService, InventoryService>();

// ==================================================
// InventoryReservation
// ==================================================

builder.Services.AddScoped<IInventoryReservationRepository, InventoryReservationRepository>();
builder.Services.AddScoped<IInventoryReservationService, InventoryReservationService>();

// ==================================================
// InventoryTransaction
// ==================================================

builder.Services.AddScoped<IInventoryTransactionRepository, InventoryTransactionRepository>();
builder.Services.AddScoped<IInventoryTransactionService, InventoryTransactionService>();

// ==================================================
// Payment
// ==================================================

builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IPaymentService, PaymentService>();

// ==================================================
// PaymentTransaction
// ==================================================

builder.Services.AddScoped<IPaymentTransactionRepository, PaymentTransactionRepository>();
builder.Services.AddScoped<IPaymentTransactionService, PaymentTransactionService>();

// ==================================================
// Refund
// ==================================================

builder.Services.AddScoped<IRefundRepository, RefundRepository>();
builder.Services.AddScoped<IRefundService, RefundService>();

// ==================================================
// ProductVariantAttribute
// ==================================================

builder.Services.AddScoped<
    IProductVariantAttributeRepository,
    ProductVariantAttributeRepository>();

builder.Services.AddScoped<
    IProductVariantAttributeService,
    ProductVariantAttributeService>();

// ==================================================
// Notification
// ==================================================

builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// ==================================================
// ProductCategory
// ==================================================

builder.Services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
builder.Services.AddScoped<IProductCategoryService, ProductCategoryService>();

// ==================================================
// Category
// ==================================================

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// ==================================================
// OrderStatusHistory
// ==================================================

builder.Services.AddScoped<IOrderStatusHistoryRepository, OrderStatusHistoryRepository>();
builder.Services.AddScoped<IOrderStatusHistoryService, OrderStatusHistoryService>();

// ==================================================
// OrderItem
// ==================================================

builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IOrderItemService, OrderItemService>();

// ==================================================
// CartItem
// ==================================================

builder.Services.AddScoped<ICartItemRepository, CartItemRepository>();
builder.Services.AddScoped<ICartItemService, CartItemService>();

// ==================================================
// Refresh Token
// ==================================================

builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();


// Password Reset Token
builder.Services.AddScoped<
    IPasswordResetTokenRepository,
    PasswordResetTokenRepository>();

builder.Services.AddScoped<
    IPasswordResetTokenService,
    PasswordResetTokenService>();

// EmailVerificationToken
builder.Services.AddScoped<IEmailVerificationTokenRepository,
    EmailVerificationTokenRepository>();

builder.Services.AddScoped<IEmailVerificationTokenService,
    EmailVerificationTokenService>();

// ==================================================
// Controllers & Swagger
// ==================================================

builder.Services.AddControllers();
builder.Services.AddControllers(options =>
{
    options.Filters.Add(
        new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter());
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // ==================================================
    // JWT Authentication
    // ==================================================

    options.AddSecurityDefinition("Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Enter your JWT token"
        });

    options.AddSecurityRequirement(
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference =
                        new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                },
                Array.Empty<string>()
            }
        });

    // ==================================================
    // Controller Names
    // ==================================================

    options.TagActionsBy(api =>
    {
        var controller =
            api.ActionDescriptor.RouteValues["controller"];

        return new[]
        {
            controller switch
            {
                "Auth" => "Auth",
                "User" => "Users",
                "Role" => "Roles",
                "UserRole" => "User Roles",
                "Address" => "Addresses",
                "Category" => "Categories",
                "Brand" => "Brands",
                "Product" => "Products",
                "ProductImage" => "Product Images",
                "ProductVariant" => "Product Variants",
                "Attribute" => "Attributes",
                "AttributeValue" => "Attribute Values",
                "ProductCategory" => "Product Categories",
                "Cart" => "Cart",
                "CartItem" => "Cart Items",
                "Wishlist" => "Wishlist",
                "WishlistItem" => "Wishlist Items",
                "Order" => "Orders",
                "OrderItem" => "Order Items",
                "OrderAddress" => "Order Addresses",
                "OrderStatusHistory" => "Order Status History",
                "Coupon" => "Coupons",
                "CouponUsage" => "Coupon Usages",
                "Payment" => "Payments",
                "PaymentTransaction" => "Payment Transactions",
                "Refund" => "Refunds",
                "Warehouse" => "Warehouses",
                "Inventory" => "Inventory",
                "InventoryReservation" => "Inventory Reservations",
                "InventoryTransaction" => "Inventory Transactions",
                "ShippingMethod" => "Shipping Methods",
                "Shipment" => "Shipments",
                "ShipmentTrackingEvent" => "Shipment Tracking Events",
                "Review" => "Reviews",
                "Notification" => "Notifications",

                _ => controller ?? "Other"
            }
        };
    });

    // ==================================================
    // Controller Order
    // ==================================================

    options.OrderActionsBy(api =>
    {
        var controller =
            api.ActionDescriptor.RouteValues["controller"];

        return controller switch
        {
            "Auth" => "01",
            "User" => "02",
            "Role" => "03",
            "UserRole" => "04",
            "Address" => "05",
            "Category" => "06",
            "Brand" => "07",
            "Product" => "08",
            "ProductImage" => "09",
            "ProductVariant" => "10",
            "Attribute" => "11",
            "AttributeValue" => "12",
            "ProductCategory" => "13",
            "Cart" => "14",
            "CartItem" => "15",
            "Wishlist" => "16",
            "WishlistItem" => "17",
            "Order" => "18",
            "OrderItem" => "19",
            "OrderAddress" => "20",
            "OrderStatusHistory" => "21",
            "Coupon" => "22",
            "CouponUsage" => "23",
            "Payment" => "24",
            "PaymentTransaction" => "25",
            "Refund" => "26",
            "Warehouse" => "27",
            "Inventory" => "28",
            "InventoryReservation" => "29",
            "InventoryTransaction" => "30",
            "ShippingMethod" => "31",
            "Shipment" => "32",
            "ShipmentTrackingEvent" => "33",
            "Review" => "34",
            "Notification" => "35",

            _ => "99"
        };
    });
});
// ==================================================
// CORS
// ==================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("ECommercePlatformCorsPolicy", policy =>
    {
        policy
            .WithOrigins(
                "https://localhost:7217",
                "http://localhost:5215"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ==================================================
// JWT Authentication
// ==================================================

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!
                )
            )
        };
    });

// ==================================================
// Build Application
// ==================================================

var app = builder.Build();

// ==================================================
// Configure HTTP Request Pipeline
// ==================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("ECommercePlatformCorsPolicy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();