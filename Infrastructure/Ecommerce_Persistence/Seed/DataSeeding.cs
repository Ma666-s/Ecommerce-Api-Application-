using Ecommerce_Domain.Contracts.Seed;
using Ecommerce_Domain.Models.Products;
using Ecommerce_Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecommerce_Persistence.Seed
{
    public class DataSeeding : IDataSeeding
    {
        private readonly StoreDbContext context;

        public DataSeeding(StoreDbContext context)
        {
            this.context = context;
        }
        public void DataSeed()
        {
            if (context.Database.GetPendingMigrations().Any())
                context.Database.Migrate();

            if (!context.Brands.Any())
            {
                var ProductBrandData = File.ReadAllText(@"..\Infrastructure\Ecommerce_Persistence\Data\brands.json");
                var ProductBrands = JsonSerializer.Deserialize<List<ProductBrand>>(ProductBrandData);

                if (ProductBrands != null && ProductBrands.Any())
                {
                    context.Brands.AddRange(ProductBrands);
                    context.SaveChanges(); 
                }
            }

            if (!context.Types.Any())
            {
                var ProductTypeData = File.ReadAllText(@"..\Infrastructure\Ecommerce_Persistence\Data\types.json");
                var ProductTypes = JsonSerializer.Deserialize<List<ProductType>>(ProductTypeData);

                if (ProductTypes != null && ProductTypes.Any())
                {
                    context.Types.AddRange(ProductTypes);
                    context.SaveChanges(); 
                }
            }

            if (!context.Products.Any())
            {
                var ProductData = File.ReadAllText(@"..\Infrastructure\Ecommerce_Persistence\Data\products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(ProductData);

                if (products is not null && products.Any())
                {
                    context.Products.AddRange(products);
                    context.SaveChanges();
                }
            }
            context.SaveChanges();

        }


    }
}
