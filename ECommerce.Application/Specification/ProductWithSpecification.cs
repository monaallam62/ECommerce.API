using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Specification
{
    public class ProductWithSpecification : BaseSpecification<Product, int>
    {
        public ProductWithSpecification(HashSet<int> ProductIds):base(P => ProductIds.Contains(P.Id))
        {
            
        }
    }
}
