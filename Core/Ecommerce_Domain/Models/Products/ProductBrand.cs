using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce_Domain;


namespace Ecommerce_Domain.Models.Products
{
    public class ProductBrand:Base_Entity<int>
    {
        public string Name { get; set; } = null!;
    }
}
