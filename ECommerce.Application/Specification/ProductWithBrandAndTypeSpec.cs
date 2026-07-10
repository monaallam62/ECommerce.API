using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Specification
{
    public class ProductWithBrandAndTypeSpec : BaseSpecification<Product, int>
    {
        public ProductWithBrandAndTypeSpec(int? BrandId , int? TypeId): base
            //(P =>(BrandId == null || P.BrandId == BrandId) && (TypeId == null || P.TypeId == TypeId))
            (P => (!BrandId.HasValue || P.BrandId == BrandId.Value) && (!TypeId.HasValue || P.TypeId == TypeId))
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }

        public ProductWithBrandAndTypeSpec(int id ) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }  
    }
}
