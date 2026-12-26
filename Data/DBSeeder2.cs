using Microsoft.EntityFrameworkCore;

namespace Ecom.Data
{
    public static class DBSeeder2
    {
        public static async Task Initial_Seed(
            ApplicationDbContext context)
        {
            // Categories in ApplicationDbContext.cs
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { CategoryName = "Laptop" },
                    new Category { CategoryName = "Smartphone" },
                    new Category { CategoryName = "Mice" },
                    new Category { CategoryName = "Keyboard" }
                    );
                await context.SaveChangesAsync();
            }

            if (!context.Brands.Any())
            {
                context.Brands.AddRange(
                    new Brand { BrandName = "ASUS" },
                    new Brand { BrandName = "Apple" },
                    new Brand { BrandName = "Lenovo" },
                    new Brand { BrandName = "Andrew Tate" }
                    );
                await context.SaveChangesAsync();
            }
            if (!context.Products.Any()) {
                var laptop = await context.Categories.FirstAsync(
                    category => category.CategoryName == "Laptop");
                var asus = await context.Brands.FirstAsync(
                    brand => brand.BrandName == "ASUS");
                context.Products.Add(
                    new Product
                    {
                        Name = "ASUS something",
                        Price = 1000,
                        CategoryId = laptop.Id,
                        BrandId = asus.Id
                    }
                    );
                await context.SaveChangesAsync();

            }
        }
    }
}
