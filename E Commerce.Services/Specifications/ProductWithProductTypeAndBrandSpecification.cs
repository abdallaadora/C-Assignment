using E_Commerce.Domain.Entites.ProductModule;
using E_Commerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications
{
    internal class ProductWithProductTypeAndBrandSpecification : BaseSpecifications<Product, int>
    {

        public ProductWithProductTypeAndBrandSpecification(int id) : base(P => P.Id == id)
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);

        }
        public ProductWithProductTypeAndBrandSpecification(ProductQueryParams queryParams) : base(P => (!queryParams.typeId.HasValue || P.TypeId == queryParams.typeId.Value) &&
        (!queryParams.brandId.HasValue || P.BrandId == queryParams.brandId.Value)
        && (string.IsNullOrEmpty(queryParams.search) || P.Name.ToLower().Contains(queryParams.search.ToLower())))
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);


            switch (queryParams.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderByAsc(P => P.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(P => P.Name);
                    break;
                case ProductSortingOptions.PriceAsc: 
                    AddOrderByAsc(P => P.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(P => P.Price);
                    break;
                default:
                    AddOrderByAsc(P => P.Id);
                    break;

            }

            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);

        }
    }
}
