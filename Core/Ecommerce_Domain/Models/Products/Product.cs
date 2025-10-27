using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce_Domain;


namespace Ecommerce_Domain.Models.Products
{
    public class Product : Base_Entity<int>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
        public decimal Price { get; set; } 
        public int BrandId { get; set; }
        public ProductBrand Brand { get; set; }
        public int TypeId { get; set; }
        public ProductType Type { get; set; }
    }
}
