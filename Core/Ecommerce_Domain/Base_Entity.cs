using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Domain
{
    public class Base_Entity<TKey>
    {
        public TKey Id { get; set; }
    }
}
