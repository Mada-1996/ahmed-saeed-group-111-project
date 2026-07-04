using Inventory.Domain.Common;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace Inventory.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int>
    {
        private readonly IHttpContextAccessor? _httpContextAccessor;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public AppDbContext() { }

      
        public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // DbSets...
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Unit> Units => Set<Unit>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<AssembledProduct> AssembledProducts => Set<AssembledProduct>();
        public DbSet<WareHouse> Warehouses => Set<WareHouse>();
        public DbSet<ProductWarehouseStock> WarehouseStocks => Set<ProductWarehouseStock>();
        public DbSet<Purchase> Purchases => Set<Purchase>();
        public DbSet<PurchaseDetails> PurchaseDetails => Set<PurchaseDetails>();
        public DbSet<Sale> Sales => Set<Sale>();
        public DbSet<SaleDetails> SaleDetails => Set<SaleDetails>();
        public DbSet<PurchaseReturn> PurchaseReturns => Set<PurchaseReturn>();
        public DbSet<PurchaseReturnDetail> PurchaseReturnDetails => Set<PurchaseReturnDetail>();
        public DbSet<SaleReturn> SaleReturns => Set<SaleReturn>();
        public DbSet<SaleReturnDetail> SaleReturnDetails => Set<SaleReturnDetail>();
        public DbSet<Assembly> Assemblies => Set<Assembly>();
        public DbSet<AssemblyDetail> AssemblyDetails => Set<AssemblyDetail>();
        public DbSet<ProductRequest> ProductRequests => Set<ProductRequest>();
        public DbSet<ProductRequestDetail> ProductRequestDetails => Set<ProductRequestDetail>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<StockMovement> StockMovements => Set<StockMovement>();

        public DbSet<BillOfMaterials> BillOfMaterials => Set<BillOfMaterials>();

        // ✅ دالة حفظ الـ Audit Trail
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                var userId = GetCurrentUserId();

                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.CreatedByUserId = userId;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedByUserId = userId;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        // ✅ دالة جيب الـ User ID الحالي
        private int GetCurrentUserId()
        {
            if (_httpContextAccessor == null)
                return 0;

            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
                return userId;

            return 0;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            foreach (var foreignKey in builder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Composite PK for RolePermission
            builder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            builder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);

            builder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany()
                .HasForeignKey(rp => rp.PermissionId);

            builder.Entity<StockMovement>()
                .Property(s => s.MovementType)
                .HasConversion<string>();

            builder.Entity<ProductRequest>()
                .Property(p => p.Status)
                .HasConversion<string>();

            builder.Entity<Product>().ToTable("Products");
            builder.Entity<ProductWarehouseStock>().ToTable("ProductWarehouseStock");

            // AssembledProduct → Category
            builder.Entity<AssembledProduct>()
                .HasOne(ap => ap.Category)
                .WithMany(c => c.AssembledProducts)
                .HasForeignKey(ap => ap.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // AssembledProduct → Unit
            builder.Entity<AssembledProduct>()
                .HasOne(ap => ap.Unit)
                .WithMany(u => u.AssembledProducts)
                .HasForeignKey(ap => ap.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

            // BillOfMaterials → AssembledProduct
            builder.Entity<BillOfMaterials>()
                .HasOne(b => b.AssembledProduct)
                .WithMany(ap => ap.BillOfMaterials)
                .HasForeignKey(b => b.AssembledProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // BillOfMaterials → Product (Raw)
            builder.Entity<BillOfMaterials>()
                .HasOne(b => b.RawProduct)
                .WithMany(p => p.RawMaterials)
                .HasForeignKey(b => b.RawProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Assembly → AssembledProduct
            builder.Entity<Assembly>()
                .HasOne(a => a.AssembledProduct)
                .WithMany(ap => ap.Assemblies)
                .HasForeignKey(a => a.AssembledProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Assembly → Warehouse
            builder.Entity<Assembly>()
                .HasOne(a => a.Warehouse)
                .WithMany(w => w.Assemblies)
                .HasForeignKey(a => a.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Assembly → AssemblyDetail
            builder.Entity<AssemblyDetail>()
                .HasOne(ad => ad.Assembly)
                .WithMany(a => a.Details)
                .HasForeignKey(ad => ad.AssemblyId)
                .OnDelete(DeleteBehavior.Cascade);

            // AssemblyDetail → Product (Component)
            builder.Entity<AssemblyDetail>()
                .HasOne(ad => ad.ComponentProduct)
                .WithMany()
                .HasForeignKey(ad => ad.ComponentProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}