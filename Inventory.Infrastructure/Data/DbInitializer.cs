using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Inventory.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
           
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new ApplicationRole { Name = "Admin" });

            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new ApplicationRole { Name = "User" });

           
            if (await userManager.FindByEmailAsync("admin@inventory.com") == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@inventory.com",
                    Email = "admin@inventory.com",
                    FullName = "System Admin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // ✅ Categories
            if (!await context.Categories.AnyAsync())
            {
                await context.Categories.AddRangeAsync(
                    new Category { Name = "Electronics", Description = "Electronic devices", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Category { Name = "Clothing", Description = "Apparel and fashion", IsActive = true, CreatedAt = DateTime.UtcNow }
                );
                await context.SaveChangesAsync();
            }

            // ✅ Units
            if (!await context.Units.AnyAsync())
            {
                await context.Units.AddRangeAsync(
                    new Unit { Name = "Piece", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Unit { Name = "Kg", IsActive = true, CreatedAt = DateTime.UtcNow }
                );
                await context.SaveChangesAsync();
            }

            // ✅ Warehouses
            if (!await context.Warehouses.AnyAsync())
            {
                await context.Warehouses.AddRangeAsync(
                    new WareHouse { Name = "Main Warehouse", Location = "Cairo", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new WareHouse { Name = "Secondary Warehouse", Location = "Alex", IsActive = true, CreatedAt = DateTime.UtcNow }
                );
                await context.SaveChangesAsync();
            }

            // ✅ Products
            if (!await context.Products.AnyAsync())
            {
                var category = await context.Categories.FirstOrDefaultAsync();
                var unit = await context.Units.FirstOrDefaultAsync();
                if (category != null && unit != null)
                {
                    await context.Products.AddRangeAsync(
                        new Product { Name = "Samsung", Description = "Samsung phone", Price = 1000, CategoryId = category.Id, UnitId = unit.Id, IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Product { Name = "I Phone", Description = "Apple phone", Price = 2000, CategoryId = category.Id, UnitId = unit.Id, IsActive = true, CreatedAt = DateTime.UtcNow }
                    );
                    await context.SaveChangesAsync();
                }
            }

            // ✅ AssembledProducts
            if (!await context.AssembledProducts.AnyAsync())
            {
                var category = await context.Categories.FirstOrDefaultAsync();
                var unit = await context.Units.FirstOrDefaultAsync();
                var product = await context.Products.FirstOrDefaultAsync();

                if (category != null && unit != null && product != null)
                {
                    var assembled = new AssembledProduct
                    {
                        Name = "Board",
                        Description = "Electronic board",
                        Price = 100,
                        IsActive = true,
                        CategoryId = category.Id,
                        UnitId = unit.Id,
                        CreatedAt = DateTime.UtcNow
                    };
                    await context.AssembledProducts.AddAsync(assembled);
                    await context.SaveChangesAsync();

                    // ✅ BillOfMaterials
                    await context.BillOfMaterials.AddAsync(new BillOfMaterials
                    {
                        AssembledProductId = assembled.Id,
                        RawProductId = product.Id,
                        QuantityRequired = 1,
                        CreatedAt = DateTime.UtcNow
                    });
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}