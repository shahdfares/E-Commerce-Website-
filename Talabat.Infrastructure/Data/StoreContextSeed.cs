using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Talabat.Core.Entity.OrderAggregate;
using Talabat.Core.Entity.Products;

namespace Talabat.Infrastructure.Data
{
    public class StoreContextSeed 
    {
        public async static Task SeedAsync(StoreDbContext _dbContext)
        {
            if (_dbContext.ProductBrands.Count() == 0)
            {
                var productBrandData = File.ReadAllText("../Talabat.Infrastructure/Data/DataSeeds/brands.json");

                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(productBrandData);

                if (brands?.Count() > 0)
                {
                    brands = brands.Select(B => new ProductBrand
                   {
                       Name = B.Name,
                   }).ToList();
                   
                    foreach (var brand in brands)
                    {
                        _dbContext.Set<ProductBrand>().Add(brand);
                    }
                    await _dbContext.SaveChangesAsync();
                } 
            }

            if (_dbContext.ProductCategories.Count() == 0)
            {
                var productCategoryData = File.ReadAllText("../Talabat.Infrastructure/Data/DataSeeds/categories.json");
                var categories = JsonSerializer.Deserialize<List<ProductCategory>>(productCategoryData);
               
                if (categories?.Count() > 0)
                {
                    categories = categories.Select(C => new ProductCategory
                    {
                        Name = C.Name,
                    }).ToList();

                    foreach (var category in categories)
                    {
                        _dbContext.Set<ProductCategory>().Add(category);
                    }
                    await _dbContext.SaveChangesAsync(); 
                }
            }

            if (_dbContext.Products.Count() == 0)
            {
                var productData = File.ReadAllText("../Talabat.Infrastructure/Data/DataSeeds/products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(productData);

                if (products?.Count() > 0)
                {
                    foreach(var product in products)
                    {
                        _dbContext.Set<Product>().Add(product);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }

            if (_dbContext.DeliveryMethod?.Count() == 0)
            {
                var deliveryMethodData = File.ReadAllText("../Talabat.Infrastructure/Data/DataSeeds/delivery.json");
                var deliveryMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(deliveryMethodData);

                if (deliveryMethods?.Count() > 0)
                {
                    foreach (var deliveryMethod in deliveryMethods)
                    {
                        _dbContext.Set<DeliveryMethod>().Add(deliveryMethod);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }

        }
    }
}
