using ECommerce.Application.Common;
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
        public ProductWithBrandAndTypeSpec(ProductQueryParams queryParams): base
            //(P =>(BrandId == null || P.BrandId == BrandId) && (TypeId == null || P.TypeId == TypeId))
            (P => (!queryParams.BrandId.HasValue || P.BrandId == queryParams.BrandId.Value) && (!queryParams.TypeId.HasValue || P.TypeId == queryParams.TypeId)
            && (string.IsNullOrWhiteSpace(queryParams.Search) || P.Name.ToLower().Contains(queryParams.Search.ToLower())))
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);

            switch (queryParams.Sort)
            {
                case ProductSortOptions.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;
                case ProductSortOptions.NameDesc:
                    AddOrderByDesc(P => P.Name);
                    break;
                case ProductSortOptions.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;
                case ProductSortOptions.PriceDesc:
                    AddOrderByDesc(P => P.Price);
                    break;
                default:
                    AddOrderBy(P => P.Id);
                    break;
            }
            //Pagination
            ApplyPagination(queryParams.PageSize , queryParams.PageIndex);
        }

        public ProductWithBrandAndTypeSpec(int id ) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }  
    }
}
